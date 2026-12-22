using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.Player;

/// <summary>
/// Third-person CharacterBody3D with camera-relative movement, mouse look, and forgiving fall recovery.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
    [Export] public float WalkSpeed { get; set; } = 5.5f;
    [Export] public float SprintSpeed { get; set; } = 8.25f;
    [Export] public float JumpVelocity { get; set; } = 4.6f;
    [Export] public float MouseSensitivity { get; set; } = 0.0024f;
    [Export] public float MinPitchDegrees { get; set; } = -35f;
    [Export] public float MaxPitchDegrees { get; set; } = 50f;
    [Export] public float FallRecoveryY { get; set; } = -10f;
    [Export] public NodePath CameraPivotPath { get; set; } = "CameraPivot";
    [Export] public Vector3 RespawnPosition { get; set; } = new(0f, 1.1f, 8f);

    private Node3D _cameraPivot = null!;
    private float _pitch;
    private float Gravity => (float)ProjectSettings.GetSetting("physics/3d/default_gravity");

    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        _cameraPivot = GetNode<Node3D>(CameraPivotPath);
        Input.MouseMode = Input.MouseModeEnum.Captured;
        AddToGroup("player");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-motion.Relative.X * MouseSensitivity);
            _pitch = Mathf.Clamp(
                _pitch - motion.Relative.Y * MouseSensitivity,
                Mathf.DegToRad(MinPitchDegrees),
                Mathf.DegToRad(MaxPitchDegrees));
            _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
                ? Input.MouseModeEnum.Visible
                : Input.MouseModeEnum.Captured;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseButton { Pressed: true } && Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        var velocity = Velocity;

        if (!IsOnFloor())
        {
            velocity.Y -= Gravity * dt;
        }
        else if (Input.IsActionJustPressed("jump"))
        {
            velocity.Y = JumpVelocity;
        }

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var direction = (GlobalTransform.Basis * new Vector3(input.X, 0f, input.Y)).Normalized();
        var speed = Input.IsActionPressed("sprint") ? SprintSpeed : WalkSpeed;

        if (direction != Vector3.Zero)
        {
            velocity.X = direction.X * speed;
            velocity.Z = direction.Z * speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0f, speed);
            velocity.Z = Mathf.MoveToward(velocity.Z, 0f, speed);
        }

        Velocity = velocity;
        MoveAndSlide();

        if (GlobalPosition.Y < FallRecoveryY)
        {
            RecoverFromFall();
        }
    }

    private void RecoverFromFall()
    {
        GlobalPosition = RespawnPosition;
        Velocity = Vector3.Zero;
        GD.Print("The Unbinding: recovered from a fall. Story mode keeps the path forgiving.");
    }
}
