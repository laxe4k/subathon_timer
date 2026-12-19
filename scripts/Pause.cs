
using System;
using System.Globalization;

public class CPHInline
{
    public bool Execute()
    {
        if (CPH.GetGlobalVar<bool>("SubathonPaused", true))
            return false;

        string value = CPH.GetGlobalVar<string>("SubathonTime", true);

        if (string.IsNullOrWhiteSpace(value))
            return false;

        DateTimeOffset endTime;

        if (!DateTimeOffset.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out endTime))
            return false;

        long remaining = Math.Max(
            0L,
            (long)Math.Ceiling((endTime - DateTimeOffset.Now).TotalSeconds)
        );

        CPH.SetGlobalVar("SubathonPausedRemaining", remaining, true);
        CPH.SetGlobalVar("SubathonPaused", true, true);

        return true;
    }
}
