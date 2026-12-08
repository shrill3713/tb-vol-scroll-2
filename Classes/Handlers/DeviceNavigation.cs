namespace tb_vol_scroll.Classes.Handlers
{
    internal static class DeviceNavigation
    {
        // Device switching stops at either end of the list, as the original UI intends.
        public static int NextIndex(int currentIndex, int count, bool forward)
        {
            if (currentIndex < 0 || currentIndex >= count) return -1;
            int next = currentIndex + (forward ? 1 : -1);
            return next >= 0 && next < count ? next : -1;
        }
    }
}
