namespace TheUnbinding.Core;

/// <summary>
/// The marooned Tollstone: read the drift log, set the three drift anchors in any order,
/// then light the distress beacon. Nothing fails, and finished steps ignore repeats.
/// </summary>
public sealed class Chapter7Mechanism
{
    public const int AnchorCount = 3;

    private readonly bool[] _anchors = new bool[AnchorCount];

    public bool DriftLogRead { get; private set; }
    public int AnchorsSet { get; private set; }
    public bool AnchorsHolding => AnchorsSet >= AnchorCount;
    public bool BeaconLit { get; private set; }
    public bool IsComplete => BeaconLit;

    public bool ReadDriftLog()
    {
        if (DriftLogRead)
        {
            return false;
        }

        DriftLogRead = true;
        return true;
    }

    public bool IsAnchorSet(int index)
    {
        return index >= 0 && index < AnchorCount && _anchors[index];
    }

    /// <summary>Sets one drift anchor. Zero-based index; out-of-range indexes are ignored.</summary>
    public bool SetAnchor(int index)
    {
        if (!DriftLogRead || index < 0 || index >= AnchorCount || _anchors[index])
        {
            return false;
        }

        _anchors[index] = true;
        AnchorsSet++;
        return true;
    }

    public bool LightBeacon()
    {
        if (!AnchorsHolding || BeaconLit)
        {
            return false;
        }

        BeaconLit = true;
        return true;
    }
}
