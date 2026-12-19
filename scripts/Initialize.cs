
using System;

public class CPHInline
{
    public bool Execute()
    {
        DateTimeOffset endTime = DateTimeOffset.Now.AddHours(24);

        CPH.SetGlobalVar("SubathonTime", endTime.ToString("O"), true);
        CPH.SetGlobalVar("SubathonCountdown", "24:00:00", true);
        CPH.SetGlobalVar("SubathonPaused", false, true);
        CPH.SetGlobalVar("SubathonPausedRemaining", 0L, true);
        CPH.SetGlobalVar("SubathonBitsRemainder", 0, true);

        return true;
    }
}
