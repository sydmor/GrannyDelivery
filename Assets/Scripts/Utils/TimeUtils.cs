// Contributor: Michael Klein

public static class TimeUtils
{
    public static string FormatTimer(int seconds)
    {
        int minutes = seconds / 60;
        int secs = seconds % 60;
        string secsString = FormatSecondsPart(secs);
        return "" + minutes + ":" + secsString;
    }

    private static string FormatSecondsPart(int seconds)
    {
        if (seconds >= 10)
            return seconds.ToString();
        else if (seconds > 0)
            return "0" + seconds.ToString();
        else
            return "00";
    }
}
