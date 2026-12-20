namespace ReSizeWindow.Tests
{
    internal static class StartMenuPolicyTests
    {
        public static void Run()
        {
            PlainRelease_IsNotMasked();
            ReleaseAfterDrag_IsMaskedOnce();
            BlockLeftWin_MasksOnlyLeft();
            BlockLeftWin_IgnoredWhenDisabled();
            ReleaseAfterDrag_MaskedEvenWhenDisabled();
            AltDrag_MasksOnlyAltRelease();
        }

        private static void PlainRelease_IsNotMasked()
        {
            var policy = new StartMenuPolicy();
            TestRunner.AssertEqual("plain left", false, policy.ShouldMaskRelease(HoldKey.Win, true));
            TestRunner.AssertEqual("plain right", false, policy.ShouldMaskRelease(HoldKey.Win, false));
        }

        private static void ReleaseAfterDrag_IsMaskedOnce()
        {
            var policy = new StartMenuPolicy();
            policy.MarkUsed(HoldKey.Win);
            TestRunner.AssertEqual("after drag", true, policy.ShouldMaskRelease(HoldKey.Win, false));
            TestRunner.AssertEqual("next plain release", false, policy.ShouldMaskRelease(HoldKey.Win, false));
        }

        private static void BlockLeftWin_MasksOnlyLeft()
        {
            var policy = new StartMenuPolicy { BlockLeftWin = true };
            TestRunner.AssertEqual("blocked left", true, policy.ShouldMaskRelease(HoldKey.Win, true));
            TestRunner.AssertEqual("blocked left again", true, policy.ShouldMaskRelease(HoldKey.Win, true));
            TestRunner.AssertEqual("right unaffected", false, policy.ShouldMaskRelease(HoldKey.Win, false));
        }

        private static void BlockLeftWin_IgnoredWhenDisabled()
        {
            var policy = new StartMenuPolicy { BlockLeftWin = true, Enabled = false };
            TestRunner.AssertEqual("paused left", false, policy.ShouldMaskRelease(HoldKey.Win, true));
        }

        private static void ReleaseAfterDrag_MaskedEvenWhenDisabled()
        {
            var policy = new StartMenuPolicy();
            policy.MarkUsed(HoldKey.Win);
            policy.Enabled = false;
            TestRunner.AssertEqual("paused mid-drag", true, policy.ShouldMaskRelease(HoldKey.Win, true));
        }

        private static void AltDrag_MasksOnlyAltRelease()
        {
            var policy = new StartMenuPolicy();
            policy.MarkUsed(HoldKey.Alt);
            TestRunner.AssertEqual("win during alt drag", false, policy.ShouldMaskRelease(HoldKey.Win, true));
            TestRunner.AssertEqual("alt after drag", true, policy.ShouldMaskRelease(HoldKey.Alt, false));
            TestRunner.AssertEqual("next plain alt", false, policy.ShouldMaskRelease(HoldKey.Alt, false));
        }
    }
}
