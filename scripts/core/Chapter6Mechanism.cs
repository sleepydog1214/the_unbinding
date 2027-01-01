namespace TheUnbinding.Core;

public sealed class Chapter6Mechanism
{
    public const int RequiredMirrorTurns = 3;

    public bool TideMarkerRead { get; private set; }
    public int MirrorTurns { get; private set; }
    public bool MirrorAligned => MirrorTurns >= RequiredMirrorTurns;
    public bool CrossingStabilized { get; private set; }
    public bool IsComplete => CrossingStabilized;

    public bool ReadTideMarker()
    {
        if (TideMarkerRead)
        {
            return false;
        }

        TideMarkerRead = true;
        return true;
    }

    public bool TurnMirror()
    {
        if (!TideMarkerRead || MirrorAligned)
        {
            return false;
        }

        MirrorTurns++;
        return true;
    }

    public bool StabilizeCrossing()
    {
        if (!MirrorAligned || CrossingStabilized)
        {
            return false;
        }

        CrossingStabilized = true;
        return true;
    }
}