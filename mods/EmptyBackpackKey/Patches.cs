using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime.InteropTypes;

namespace EmptyBackpackKey;

internal static class Patches
{
    // Backpack field offsets from the IL2CPP metadata of this build
    // (Unity 6000.3.25f1, metadata v39). See the README for how they were found.
    private const int TapTimeOffset = 0x50;
    private const int WaitingForSecondOffset = 0x54;
    private const int UnloadingOffset = 0x4C;
    private const int SentToBeltOffset = 0x5C;

    private static bool wasDown;
    private static bool requested;
    private static byte unloadingBefore;

    public static void UpdatePrefix(Il2CppObjectBase __instance)
    {
        IntPtr self = __instance.Pointer;

        bool down = Plugin.IsEmptyKeyDown();
        requested = down && !wasDown;
        wasDown = down;

        if (requested)
        {
            // Same state Backpack.Activate sets when it decides to tip the pack out.
            Marshal.WriteInt32(self, TapTimeOffset, BitConverter.SingleToInt32Bits(-10f));
            Marshal.WriteByte(self, WaitingForSecondOffset, 0);
            Marshal.WriteInt32(self, SentToBeltOffset, 0);
            Marshal.WriteByte(self, UnloadingOffset, 1);
        }

        unloadingBefore = Marshal.ReadByte(self, UnloadingOffset);
    }

    public static void UpdatePostfix(Il2CppObjectBase __instance)
    {
        if (Plugin.KeepDoubleTap.Value)
            return;

        IntPtr self = __instance.Pointer;

        // The vanilla double-tap sets "unloading" inside Update. If it was not us
        // who asked for it this frame, clear it before Unload() ever sees it.
        if (!requested && unloadingBefore == 0 && Marshal.ReadByte(self, UnloadingOffset) != 0)
            Marshal.WriteByte(self, UnloadingOffset, 0);
    }
}
