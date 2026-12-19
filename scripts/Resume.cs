
using System;

public class CPHInline
{
    public bool Execute()
    {
        if (!CPH.GetGlobalVar<bool>("SubathonPaused", true))
            return false;

        long remaining = CPH.GetGlobalVar<long>(
            "SubathonPausedRemaining",
            true
        );

        remaining = Math.Max(0L, remaining);

        DateTimeOffset endTime = DateTimeOffset.Now.AddSeconds(remaining);

        CPH.SetGlobalVar("SubathonTime", endTime.ToString("O"), true);
        CPH.SetGlobalVar("SubathonPausedRemaining", 0L, true);
        CPH.SetGlobalVar("SubathonPaused", false, true);

        return true;
    }
}
