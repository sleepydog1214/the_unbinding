namespace TheUnbinding.Core;

public sealed class Chapter5Mechanism
{
    public bool LedgerRead { get; private set; }
    public bool SteamDiverted { get; private set; }
    public bool FlywheelReleased { get; private set; }
    public bool IsComplete => FlywheelReleased;

    public bool ReadLedger()
    {
        if (LedgerRead)
        {
            return false;
        }

        LedgerRead = true;
        return true;
    }

    public bool DivertSteam()
    {
        if (!LedgerRead || SteamDiverted)
        {
            return false;
        }

        SteamDiverted = true;
        return true;
    }

    public bool ReleaseFlywheel()
    {
        if (!SteamDiverted || FlywheelReleased)
        {
            return false;
        }

        FlywheelReleased = true;
        return true;
    }
}