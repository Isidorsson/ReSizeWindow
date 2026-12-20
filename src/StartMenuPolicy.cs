namespace ReSizeWindow
{
    // Decides whether a hold key release should be kept from opening the Start menu (Win)
    // or activating the window's menu bar (Alt).
    internal sealed class StartMenuPolicy
    {
        private HoldKey? usedKey;

        public bool Enabled { get; set; }
        public bool BlockLeftWin { get; set; }

        public StartMenuPolicy()
        {
            Enabled = true;
        }

        public void MarkUsed(HoldKey key)
        {
            usedKey = key;
        }

        public bool ShouldMaskRelease(HoldKey key, bool isLeftWin)
        {
            bool usedForDrag = usedKey == key;
            if (usedForDrag) usedKey = null;
            return usedForDrag || (Enabled && BlockLeftWin && isLeftWin);
        }
    }
}
