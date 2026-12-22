using System;
using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Scene 2 set-piece interactable. One press, generous range, and it stays quiet until the story enables it.
/// </summary>
public partial class StoryInteractable : GreyboxInteractable
{
    public bool StoryEnabled { get; set; }
    public bool Spent { get; private set; }

    public event Action<StoryInteractable>? Activated;

    public override bool CanUse => InteractableRules.StoryCanUse(StoryEnabled, Spent);

    public override string Interact()
    {
        if (!CanUse)
        {
            return Feedback;
        }

        Spent = true;
        var feedback = base.Interact();
        Activated?.Invoke(this);
        return feedback;
    }

    public void Rearm()
    {
        Spent = false;
    }
}
