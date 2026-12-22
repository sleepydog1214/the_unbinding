using Godot;
using TheUnbinding.Core;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Player;

/// <summary>
/// Third-person CharacterBody3D with camera-relative movement, mouse and gamepad look,
/// toggle sprint, generous interaction, and forgiving fall recovery.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
    [Export] public float WalkSpeed { get; set; } = 5.5f;
    [Export] public float SprintSpeed { get; set; } = 8.25f;
    [Export] public float JumpVelocity { get; set; } = 4.6f;
    [Export] public float MouseSensitivity { get; set; } = 0.0024f;
    [Export] public float GamepadLookSensitivity { get; set; } = 2.4f;
    [Export] public float MinPitchDegrees { get; set; } = -35f;
    [Export] public float MaxPitchDegrees { get; set; } = 50f;
    [Export] public float FallRecoveryY { get; set; } = -10f;
    [Export] public float InteractRange { get; set; } = 4.5f;
    [Export] public NodePath CameraPivotPath { get; set; } = "CameraPivot";
    [Export] public Vector3 RespawnPosition { get; set; } = new(0f, 1.1f, 8f);

    private Node3D _cameraPivot = null!;
    private HudController? _hud;
    private GreyboxInteractable? _nearbyInteractable;
    private float _pitch;
    private bool _sprinting;
    private float Gravity => (float)ProjectSettings.GetSetting("physics/3d/default_gravity");

    public bool IsSprinting => _sprinting;
    public bool StoryLocked { get; private set; }
    public GreyboxInteractable? NearbyInteractable => _nearbyInteractable;

    public void SetStoryLocked(bool locked)
    {
        StoryLocked = locked;
        if (!locked)
        {
            return;
        }

        Velocity = Vector3.Zero;
        _sprinting = false;
        _nearbyInteractable = null;
        ResolveHud();
        _hud?.SetSprinting(false);
        _hud?.HideInteractPrompt();
    }

    public void SetMouseCaptured(bool captured)
    {
        Input.MouseMode = captured
            ? Input.MouseModeEnum.Captured
            : Input.MouseModeEnum.Visible;
    }

    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        _cameraPivot = GetNode<Node3D>(CameraPivotPath);
        Input.MouseMode = Input.MouseModeEnum.Captured;
        AddToGroup("player");
        ResolveHud();
        _hud?.SetSprinting(_sprinting);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (StoryLocked)
        {
            return;
        }

        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            ApplyLook(-motion.Relative.X * MouseSensitivity, -motion.Relative.Y * MouseSensitivity);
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
        ResolveHud();

        var velocity = Velocity;

        if (!IsOnFloor())
        {
            velocity.Y -= Gravity * dt;
        }

        if (StoryLocked)
        {
            velocity.X = 0f;
            velocity.Z = 0f;
            Velocity = velocity;
            MoveAndSlide();
            if (GlobalPosition.Y < FallRecoveryY)
            {
                RecoverFromFall();
            }

            return;
        }

        ApplyGamepadLook(dt);
        UpdateSprintToggle();
        UpdateInteraction();

        if (IsOnFloor() && Input.IsActionJustPressed("jump"))
        {
            velocity.Y = JumpVelocity;
        }

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var direction = (GlobalTransform.Basis * new Vector3(input.X, 0f, input.Y)).Normalized();
        var speed = _sprinting ? SprintSpeed : WalkSpeed;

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

    private void ResolveHud()
    {
        _hud ??= GetTree().GetFirstNodeInGroup("hud") as HudController;
        _hud ??= GetNodeOrNull<HudController>("../Hud");
    }

    private void ApplyGamepadLook(float dt)
    {
        var look = Input.GetVector("look_left", "look_right", "look_up", "look_down");
        if (look.LengthSquared() < 0.0001f)
        {
            return;
        }

        ApplyLook(-look.X * GamepadLookSensitivity * dt, -look.Y * GamepadLookSensitivity * dt);
    }

    private void ApplyLook(float yawDelta, float pitchDelta)
    {
        RotateY(yawDelta);
        _pitch = Mathf.Clamp(
            _pitch + pitchDelta,
            Mathf.DegToRad(MinPitchDegrees),
            Mathf.DegToRad(MaxPitchDegrees));
        _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
    }

    private void UpdateSprintToggle()
    {
        if (!Input.IsActionJustPressed("sprint"))
        {
            return;
        }

        _sprinting = !_sprinting;
        _hud?.SetSprinting(_sprinting);
        GD.Print(_sprinting
            ? "The Unbinding: sprint toggled on."
            : "The Unbinding: sprint toggled off.");
    }

    private void UpdateInteraction()
    {
        _nearbyInteractable = FindNearbyInteractable();
        if (_nearbyInteractable != null)
        {
            _hud?.ShowInteractPrompt(_nearbyInteractable.Prompt);
        }
        else
        {
            _hud?.HideInteractPrompt();
        }

        if (_nearbyInteractable != null && Input.IsActionJustPressed("interact"))
        {
            var feedback = _nearbyInteractable.Interact();
            _hud?.ShowFeedback(feedback);
        }
    }

    private GreyboxInteractable? FindNearbyInteractable()
    {
        GreyboxInteractable? nearest = null;
        var nearestDistance = float.MaxValue;

        foreach (var node in GetTree().GetNodesInGroup("interactable"))
        {
            if (node is not GreyboxInteractable interactable)
            {
                continue;
            }

            var range = Mathf.Max(InteractRange, interactable.InteractRange);
            var distance = GlobalPosition.DistanceTo(interactable.GlobalPosition);
            if (distance > range || distance >= nearestDistance)
            {
                continue;
            }

            nearest = interactable;
            nearestDistance = distance;
        }

        return nearest;
    }

    private void RecoverFromFall()
    {
        GlobalPosition = RespawnPosition;
        Velocity = Vector3.Zero;
        GD.Print("The Unbinding: recovered from a fall. Story mode keeps the path forgiving.");
    }
}
