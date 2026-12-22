using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Closed alley gate toward the catwalks. Scene 1 opens it after any dialogue choice.
/// </summary>
public partial class AlleyGate : Node3D
{
    private StaticBody3D? _body;
    private bool _open;

    public bool IsOpen => _open;

    public override void _Ready()
    {
        _body = GetNodeOrNull<StaticBody3D>("Body");
    }

    public void Open()
    {
        if (_open)
        {
            return;
        }

        _open = true;
        if (_body != null)
        {
            _body.CollisionLayer = 0;
            _body.CollisionMask = 0;
            foreach (var child in _body.GetChildren())
            {
                if (child is CollisionShape3D shape)
                {
                    shape.Disabled = true;
                }
            }
        }

        var tween = CreateTween();
        tween.TweenProperty(this, "position:y", Position.Y + 4.4f, 1.15f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        GD.Print("The Unbinding: alley gate opened toward the catwalks.");
    }
}
