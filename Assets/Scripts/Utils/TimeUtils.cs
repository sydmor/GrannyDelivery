public static class TimeUtils
{
    public static string FormatTimer(int seconds)
    {
        int minutes = seconds / 60;
        int secs = seconds % 60;
        string secsString = (secs == 0) ? "00" : secs.ToString();
        return "" + minutes + ":" + secsString;
    }
}
