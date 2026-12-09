using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;

namespace EmptyBackpackKey;

[BepInPlugin(Guid, Name, Version)]
public sealed class Plugin : BasePlugin
{
    public const string Guid = "com.aaron.lostbitcoin.emptybackpack";
    public const string Name = "Empty Backpack Key";
    public const string Version = "1.0.0"; // x-release-please-version

    internal static ConfigEntry<string> EmptyKey = null!;
    internal static ConfigEntry<bool> KeepDoubleTap = null!;
    internal static int VirtualKey;

    public override void Load()
    {
        EmptyKey = Config.Bind(
            "Keys",
            "EmptyKey",
            "F8",
            "Key that empties the backpack. Names: A-Z, 0-9, F1-F12, Space, Enter, Tab, " +
            "Escape, Backspace, LeftShift, RightShift, LeftCtrl, RightCtrl, LeftAlt, RightAlt, " +
            "UpArrow, DownArrow, LeftArrow, RightArrow, MouseLeft, MouseRight, MouseMiddle. " +
            "Takes effect on the next launch.");

        KeepDoubleTap = Config.Bind(
            "Behaviour",
            "KeepDoubleTap",
            false,
            "Keep the vanilla double-tap of the backpack key to empty the backpack.");

        if (!TryParseKey(EmptyKey.Value, out VirtualKey))
        {
            Log.LogError($"Unknown key name '{EmptyKey.Value}'; falling back to F8.");
            VirtualKey = 0x77;
        }

        var backpack = FindBackpackType();
        if (backpack == null)
        {
            Log.LogError("Could not find ScrapFortune.Player.Backpack in the loaded interop assemblies; mod inactive.");
            return;
        }

        var update = AccessTools.Method(backpack, "Update", Type.EmptyTypes);
        if (update == null)
        {
            Log.LogError($"Found {backpack.FullName} but not its Update method; mod inactive.");
            return;
        }

        var harmony = new Harmony(Guid);
        harmony.Patch(
            update,
            prefix: new HarmonyMethod(typeof(Patches), nameof(Patches.UpdatePrefix)),
            postfix: new HarmonyMethod(typeof(Patches), nameof(Patches.UpdatePostfix)));

        Log.LogInfo($"Patched {backpack.FullName}.Update. Empty key: {EmptyKey.Value} (vk 0x{VirtualKey:X2}). " +
                    $"Double-tap emptying: {(KeepDoubleTap.Value ? "kept" : "disabled")}.");
    }

    private static Type? FindBackpackType()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                types = e.Types.Where(t => t != null).Select(t => t!).ToArray();
            }

            foreach (var type in types)
            {
                if (type != null && type.Name == "Backpack" &&
                    type.Namespace != null && type.Namespace.EndsWith("ScrapFortune.Player", StringComparison.Ordinal))
                {
                    return type;
                }
            }
        }

        return null;
    }

    internal static bool IsEmptyKeyDown()
    {
        return (GetAsyncKeyState(VirtualKey) & 0x8000) != 0;
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static readonly Dictionary<string, int> NamedKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Space"] = 0x20,
        ["Enter"] = 0x0D,
        ["Return"] = 0x0D,
        ["Tab"] = 0x09,
        ["Escape"] = 0x1B,
        ["Esc"] = 0x1B,
        ["Backspace"] = 0x08,
        ["LeftShift"] = 0xA0,
        ["RightShift"] = 0xA1,
        ["LeftCtrl"] = 0xA2,
        ["RightCtrl"] = 0xA3,
        ["LeftAlt"] = 0xA4,
        ["RightAlt"] = 0xA5,
        ["UpArrow"] = 0x26,
        ["DownArrow"] = 0x28,
        ["LeftArrow"] = 0x25,
        ["RightArrow"] = 0x27,
        ["MouseLeft"] = 0x01,
        ["MouseRight"] = 0x02,
        ["MouseMiddle"] = 0x04,
    };

    internal static bool TryParseKey(string name, out int virtualKey)
    {
        virtualKey = 0;
        name = name.Trim();
        if (name.Length == 0)
            return false;

        if (NamedKeys.TryGetValue(name, out virtualKey))
            return true;

        if (name.Length == 1)
        {
            char c = char.ToUpperInvariant(name[0]);
            if (c >= 'A' && c <= 'Z') { virtualKey = 0x41 + (c - 'A'); return true; }
            if (c >= '0' && c <= '9') { virtualKey = 0x30 + (c - '0'); return true; }
            return false;
        }

        if ((name[0] == 'F' || name[0] == 'f') && int.TryParse(name.Substring(1), out int fn) && fn >= 1 && fn <= 24)
        {
            virtualKey = 0x70 + (fn - 1);
            return true;
        }

        return false;
    }
}
