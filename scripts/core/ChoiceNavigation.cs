using System;

namespace TheUnbinding.Core;

/// <summary>
/// Dialogue-wheel highlight movement. A held stick or look axis steps once until released.
/// </summary>
public static class ChoiceNavigation
{
    public const float AxisThreshold = 0.55f;

    public static bool AxisEngaged(float vertical)
    {
        return Math.Abs(vertical) >= AxisThreshold;
    }

    public static int Step(int current, int count, float vertical)
    {
        if (count <= 0)
        {
            return 0;
        }

        current = ((current % count) + count) % count;
        if (!AxisEngaged(vertical))
        {
            return current;
        }

        return vertical < 0f
            ? (current + count - 1) % count
            : (current + 1) % count;
    }

    public static float DominantVertical(float moveVertical, float lookVertical)
    {
        return Math.Abs(lookVertical) > Math.Abs(moveVertical) ? lookVertical : moveVertical;
    }
}
