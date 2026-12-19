
using System;
using System.Globalization;

public class CPHInline
{
    public bool Execute()
    {
        long secondsToAdd = 0;
        string tier = "";
        int bits = 0;

        // ----------------------------------------
        // GIFT BOMB
        // ----------------------------------------

        if (CPH.TryGetArg("gifts", out int gifts))
        {
            if (gifts <= 0)
                return false;

            if (!CPH.TryGetArg("tier", out tier))
            {
                CPH.LogWarn("Subathon : tier de la Gift Bomb introuvable.");
                return false;
            }

            long secondsPerSub = GetSecondsPerSub(tier);

            if (secondsPerSub <= 0)
            {
                CPH.LogWarn($"Subathon : tier inconnu : {tier}");
                return false;
            }

            secondsToAdd = secondsPerSub * gifts;

            CPH.LogInfo(
                $"Subathon : Gift Bomb de {gifts} subs ({tier})."
            );
        }

        // ----------------------------------------
        // SUBSCRIPTION / GIFT SUB
        // ----------------------------------------

        else if (CPH.TryGetArg("tier", out tier))
        {
            // Une Gift Sub issue d'une Gift Bomb sera
            // comptabilisée par le trigger Gift Bomb.
            if (CPH.TryGetArg("fromGiftBomb", out bool fromGiftBomb)
                && fromGiftBomb)
            {
                CPH.LogInfo(
                    "Subathon : Gift Sub ignorée (déjà comptabilisée dans la Gift Bomb)."
                );

                return true;
            }

            secondsToAdd = GetSecondsPerSub(tier);

            if (secondsToAdd <= 0)
            {
                CPH.LogWarn($"Subathon : tier inconnu : {tier}");
                return false;
            }

            CPH.LogInfo($"Subathon : abonnement reçu ({tier}).");
        }

        // ----------------------------------------
        // CHEER / BITS
        // ----------------------------------------

        else if (CPH.TryGetArg("bits", out bits))
        {
            if (bits <= 0)
                return false;

            int previousRemainder = CPH.GetGlobalVar<int>(
                "SubathonBitsRemainder", true
            );

            long accumulatedBits = (long)previousRemainder + bits;

            long completeBlocks = accumulatedBits / 500;
            int newRemainder = (int)(accumulatedBits % 500);

            secondsToAdd = completeBlocks * 180L;

            CPH.SetGlobalVar(
                "SubathonBitsRemainder",
                newRemainder,
                true
            );

            if (secondsToAdd == 0)
            {
                CPH.LogInfo(
                    $"Subathon : {bits} Bits reçus. Reliquat : {newRemainder}/500."
                );

                return true;
            }

            CPH.LogInfo(
                $"Subathon : {bits} Bits reçus. " +
                $"{completeBlocks} tranche(s) de 500 Bits."
            );
        }
        else
        {
            CPH.LogWarn("Subathon : événement non reconnu.");
            return false;
        }

        // ----------------------------------------
        // ADD TIME
        // ----------------------------------------

        if (secondsToAdd <= 0)
            return true;

        bool paused = CPH.GetGlobalVar<bool>(
            "SubathonPaused", true
        );

        // Pendant une pause
        if (paused)
        {
            long remaining = CPH.GetGlobalVar<long>(
                "SubathonPausedRemaining", true
            );

            remaining += secondsToAdd;

            CPH.SetGlobalVar(
                "SubathonPausedRemaining",
                remaining,
                true
            );

            CPH.SetGlobalVar(
                "SubathonCountdown",
                FormatCountdown(remaining),
                true
            );
        }
        else
        {
            string value = CPH.GetGlobalVar<string>(
                "SubathonTime", true
            );

            if (string.IsNullOrWhiteSpace(value))
            {
                CPH.LogWarn("Subathon : SubathonTime est vide.");
                return false;
            }

            if (!DateTimeOffset.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTimeOffset endTime))
            {
                CPH.LogWarn("Subathon : date de fin invalide.");
                return false;
            }

            DateTimeOffset now = DateTimeOffset.Now;

            if (endTime < now)
                endTime = now;

            endTime = endTime.AddSeconds(secondsToAdd);

            CPH.SetGlobalVar(
                "SubathonTime",
                endTime.ToString("O", CultureInfo.InvariantCulture),
                true
            );

            long remaining = Math.Max(
                0L,
                (long)Math.Ceiling((endTime - now).TotalSeconds)
            );

            CPH.SetGlobalVar(
                "SubathonCountdown",
                FormatCountdown(remaining),
                true
            );
        }

        CPH.LogInfo(
            $"Subathon : +{FormatCountdown(secondsToAdd)} ajoutés."
        );

        return true;
    }

    // ----------------------------------------
    // SUB TIER DURATION
    // ----------------------------------------

    private long GetSecondsPerSub(string tier)
    {
        switch (tier.Trim().ToLowerInvariant())
        {
            case "prime":
            case "tier 1":
                return 180;

            case "tier 2":
                return 300;

            case "tier 3":
                return 720;

            default:
                return 0;
        }
    }

    // ----------------------------------------
    // COUNTDOWN FORMAT
    // ----------------------------------------

    private string FormatCountdown(long totalSeconds)
    {
        totalSeconds = Math.Max(0L, totalSeconds);

        long hours = totalSeconds / 3600;
        long minutes = (totalSeconds % 3600) / 60;
        long seconds = totalSeconds % 60;

        return string.Format(
            CultureInfo.InvariantCulture,
            "{0:D2}:{1:D2}:{2:D2}",
            hours,
            minutes,
            seconds
        );
    }
}
