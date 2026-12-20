namespace ReSizeWindow
{
    // The key held down to move and resize windows.
    internal enum HoldKey { Win, Alt }

    internal static class HoldKeys
    {
        public static bool IsDown(HoldKey key)
        {
            if (key == HoldKey.Alt) return Native.IsKeyDown(Native.VK_LMENU);
            return Native.IsKeyDown(Native.VK_LWIN) || Native.IsKeyDown(Native.VK_RWIN);
        }

        // Only left Alt counts: on many keyboard layouts right Alt is AltGr, which Windows reports as Ctrl + Alt.
        public static HoldKey? FromVirtualKey(int virtualKey)
        {
            if (virtualKey == Native.VK_LMENU) return HoldKey.Alt;
            if (virtualKey == Native.VK_LWIN || virtualKey == Native.VK_RWIN) return HoldKey.Win;
            return null;
        }
    }
}
