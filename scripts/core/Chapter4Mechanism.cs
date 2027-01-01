namespace TheUnbinding.Core;

public sealed class Chapter4Mechanism
{
    public const int RequiredBeats = 3;

    public int Progress { get; private set; }
    public bool IsComplete => Progress >= RequiredBeats;

    public bool Advance()
    {
        if (IsComplete)
        {
            return false;
        }

        Progress++;
        return true;
    }
}