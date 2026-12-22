using Godot;

namespace TheUnbinding.Companions;

/// <summary>
/// Placeholder companion that trails the player. Swap the mesh later for Bramble, Orin, or Vesper.
/// </summary>
public partial class CompanionFollower : Node3D
{
    [Export] public NodePath TargetPath { get; set; } = "../Player";
    [Export] public Vector3 FollowOffset { get; set; } = new(-2.1f, 0f, 0.4f);
    [Export] public float FollowSpeed { get; set; } = 6.5f;
    [Export] public float StopDistance { get; set; } = 0.35f;
    [Export] public string CompanionName { get; set; } = "Companion Slot";

    private Node3D? _target;

    public override void _Ready()
    {
        AddToGroup("companion");
        if (!TargetPath.IsEmpty)
        {
            _target = GetNodeOrNull<Node3D>(TargetPath);
        }

        _target ??= GetTree().GetFirstNodeInGroup("player") as Node3D;
    }

    public void SnapToTarget()
    {
        if (_target == null)
        {
            return;
        }

        var desired = _target.GlobalTransform * FollowOffset;
        desired.Y = _target.GlobalPosition.Y;
        GlobalPosition = desired;
        FaceTarget();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_target == null)
        {
            return;
        }

        var desired = _target.GlobalTransform * FollowOffset;
        desired.Y = _target.GlobalPosition.Y;

        var toTarget = desired - GlobalPosition;
        toTarget.Y = 0f;
        if (toTarget.Length() <= StopDistance)
        {
            FaceTarget();
            return;
        }

        var step = Mathf.Min(1f, FollowSpeed * (float)delta);
        GlobalPosition = GlobalPosition.Lerp(desired, step);
        FaceTarget();
    }

    private void FaceTarget()
    {
        if (_target == null)
        {
            return;
        }

        var look = _target.GlobalPosition - GlobalPosition;
        look.Y = 0f;
        if (look.LengthSquared() < 0.001f)
        {
            return;
        }

        LookAt(GlobalPosition + look, Vector3.Up);
    }
}
