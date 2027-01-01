namespace TheUnbinding.Core;

/// <summary>
/// Freeing The Lantern at the Gilded Anchorage: read the harbormaster's ledger, release the three
/// snare clamps in any order, then take the helm. Nothing fails, and finished steps ignore repeats.
/// </summary>
public sealed class Chapter8Mechanism
{
    public const int ClampCount = 3;

    private readonly bool[] _clamps = new bool[ClampCount];

    public bool LedgerRead { get; private set; }
    public int ClampsReleased { get; private set; }
    public bool LanternFree => ClampsReleased >= ClampCount;
    public bool HelmTaken { get; private set; }
    public bool IsComplete => HelmTaken;

    public bool ReadLedger()
    {
        if (LedgerRead)
        {
            return false;
        }

        LedgerRead = true;
        return true;
    }

    public bool IsClampReleased(int index)
    {
        return index >= 0 && index < ClampCount && _clamps[index];
    }

    /// <summary>Releases one snare clamp. Zero-based index; out-of-range indexes are ignored.</summary>
    public bool ReleaseClamp(int index)
    {
        if (!LedgerRead || index < 0 || index >= ClampCount || _clamps[index])
        {
            return false;
        }

        _clamps[index] = true;
        ClampsReleased++;
        return true;
    }

    public bool TakeHelm()
    {
        if (!LanternFree || HelmTaken)
        {
            return false;
        }

        HelmTaken = true;
        return true;
    }
}
