namespace TheUnbinding.Core;

/// <summary>
/// When a greybox prompt can be used. Story pieces stay quiet until enabled.
/// </summary>
public static class InteractableRules
{
    public static bool StoryCanUse(bool storyEnabled, bool spent)
    {
        return storyEnabled && !spent;
    }

    public static bool MooringCanUse(bool storyEnabled, bool aligned, bool cycling)
    {
        return storyEnabled && !aligned && !cycling;
    }
}
