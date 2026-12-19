
using System;
using System.Globalization;

public class CPHInline
{
    private bool TryGetEndTime(string value, DateTimeOffset now, out DateTimeOffset endTime)
    {
        endTime = DateTimeOffset.MinValue;

        if (DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out endTime))
            return true;

        string[] parts = value.Split(':');

        try
        {
            if (parts.Length == 3)
            {
                int hours, minutes, seconds;

                if (int.TryParse(parts[0], out hours) &&
                    int.TryParse(parts[1], out minutes) &&
                    int.TryParse(parts[2], out seconds) &&
                    hours >= 0 && minutes >= 0 && minutes < 60 &&
                    seconds >= 0 && seconds < 60)
                {
                    endTime = now.AddHours(hours)
                                 .AddMinutes(minutes)
                                 .AddSeconds(seconds);
                    return true;
                }
            }

            if (parts.Length == 2)
            {
                int minutes, seconds;

                if (int.TryParse(parts[0], out minutes) &&
                    int.TryParse(parts[1], out seconds) &&
                    minutes >= 0 && seconds >= 0 && seconds < 60)
                {
                    endTime = now.AddMinutes(minutes).AddSeconds(seconds);
                    return true;
                }
            }
        }
        catch
        {
            return false;
        }

        return false;
    }

    private string FormatCountdown(long totalSeconds)
    {
        totalSeconds = Math.Max(0L, totalSeconds);

        TimeSpan remaining = TimeSpan.FromSeconds(totalSeconds);

        if (remaining.TotalDays >= 1)
        {
            return string.Format(
                "{0:D2}:{1:D2}:{2:D2}:{3:D2}",
                (int)remaining.TotalDays,
                remaining.Hours,
                remaining.Minutes,
                remaining.Seconds
            );
        }

        return string.Format(
            "{0:D2}:{1:D2}:{2:D2}",
            (int)remaining.TotalHours,
            remaining.Minutes,
            remaining.Seconds
        );
    }

    public bool Execute()
    {
        bool paused = CPH.GetGlobalVar<bool>("SubathonPaused", true);

        if (paused)
        {
            long saved = CPH.GetGlobalVar<long>("SubathonPausedRemaining", true);

            CPH.SetGlobalVar(
                "SubathonCountdown",
                FormatCountdown(saved),
                true
            );

            return true;
        }

        string timeStr = CPH.GetGlobalVar<string>("SubathonTime", true);

        if (string.IsNullOrWhiteSpace(timeStr))
        {
            CPH.SetGlobalVar("SubathonCountdown", "00:00:00", true);
            return false;
        }

        DateTimeOffset now = DateTimeOffset.Now;
        DateTimeOffset endTime;

        if (!TryGetEndTime(timeStr.Trim(), now, out endTime))
        {
            CPH.SetGlobalVar("SubathonCountdown", timeStr, true);
            return false;
        }

        // Enregistre toujours une date de fin absolue.
        CPH.SetGlobalVar("SubathonTime", endTime.ToString("O"), true);

        long remaining = Math.Max(
            0L,
            (long)Math.Ceiling((endTime - now).TotalSeconds)
        );

        CPH.SetGlobalVar(
            "SubathonCountdown",
            FormatCountdown(remaining),
            true
        );

        return true;
    }
}
