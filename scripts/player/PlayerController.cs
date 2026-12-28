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
    private Camera3D? _camera;
    private HudController? _hud;
    private GreyboxInteractable? _nearbyInteractable;
    private float _pitch;
    private bool _sprinting;
    private Vector3 _lastSafePosition;
    private bool _vaulting;
    private float _vaultElapsed;
    private Vector3 _vaultFrom;
    private Vector3 _vaultTo;
    private uint _vaultSavedLayer = 1;
    private uint _vaultSavedMask = 1;
    private bool _catwalkCamera;
    private float _swayTime;
    private Vector3 _cameraRestPosition = new(
        CameraOcclusionMath.DefaultRestX,
        CameraOcclusionMath.DefaultRestY,
        CameraOcclusionMath.DefaultRestZ);
    private Vector3 _cameraDesiredLocal = new(
        CameraOcclusionMath.DefaultRestX,
        CameraOcclusionMath.DefaultRestY,
        CameraOcclusionMath.DefaultRestZ);
    private float _cameraDistance = CameraOcclusionMath.DefaultRestDistance();
    private float _cameraRestFov = 70f;
    private Vector3 _cameraRestRotation;
    private SphereShape3D? _cameraProbe;
    private float _gravity = 9.8f;
    private const float VaultSeconds = PlayerMotionMath.VaultSeconds;

    public bool IsSprinting => _sprinting;
    public bool StoryLocked { get; private set; }
    public bool StoryCarried { get; private set; }
    public bool IsVaulting => _vaulting;
    public GreyboxInteractable? NearbyInteractable => _nearbyInteractable;
    public Vector3 LastSafePosition => _lastSafePosition;

    /// <summary>
    /// Takes control away for dialogue and cutscenes. Gravity still applies, so a captain locked
    /// mid-jump settles to the floor. Pass <paramref name="carried"/> when a director moves the
    /// captain itself (trolley, ship lift, flight); gravity and collision then stay out of the way.
    /// </summary>
    public void SetStoryLocked(bool locked, bool carried = false)
    {
        StoryLocked = locked;
        StoryCarried = locked && carried;
        if (!locked)
        {
            return;
        }

        if (_vaulting)
        {
            // A vault runs without collision, so finish it before gravity takes over.
            FinishVault();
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
        _gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
        _cameraPivot = GetNode<Node3D>(CameraPivotPath);
        _camera = _cameraPivot.GetNodeOrNull<Camera3D>("Camera3D");
        if (_camera != null)
        {
            _cameraRestPosition = _camera.Position;
            _cameraDesiredLocal = _cameraRestPosition;
            _cameraDistance = _cameraRestPosition.Length();
            _cameraRestFov = _camera.Fov;
            _cameraRestRotation = _camera.Rotation;
        }

        Input.MouseMode = Input.MouseModeEnum.Captured;
        AddToGroup("player");
        _lastSafePosition = RespawnPosition;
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

        if (StoryLocked)
        {
            var fall = PlayerMotionMath.StoryLockedFallSpeed(Velocity.Y, IsOnFloor(), StoryCarried, _gravity, dt);
            Velocity = new Vector3(0f, fall, 0f);
            if (!StoryCarried)
            {
                MoveAndSlide();
                RememberSafeGround();
            }

            if (PlayerMotionMath.ShouldRecoverFromFall(GlobalPosition.Y, FallRecoveryY))
            {
                RecoverFromFall();
            }

            UpdateCameraOcclusion(dt);
            return;
        }

        if (!IsOnFloor())
        {
            velocity.Y -= _gravity * dt;
        }

        ApplyGamepadLook(dt);
        UpdateSprintToggle();
        UpdateInteraction();
        if (StoryLocked)
        {
            // The interact just started a story beat. Do not walk or vault out of it this frame.
            UpdateCameraOcclusion(dt);
            return;
        }

        UpdateCatwalkCamera(dt);

        if (_vaulting)
        {
            UpdateVault(dt);
            RememberSafeGround();
            if (PlayerMotionMath.ShouldRecoverFromFall(GlobalPosition.Y, FallRecoveryY))
            {
                RecoverFromFall();
            }

            UpdateCameraOcclusion(dt);
            return;
        }

        TryBeginAutoVault();
        if (_vaulting)
        {
            UpdateVault(dt);
            UpdateCameraOcclusion(dt);
            return;
        }

        if (IsOnFloor() && Input.IsActionJustPressed("jump"))
        {
            velocity.Y = JumpVelocity;
        }

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var direction = (GlobalTransform.Basis * new Vector3(input.X, 0f, input.Y)).Normalized();
        var speed = PlayerMotionMath.Speed(_sprinting, WalkSpeed, SprintSpeed);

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
        RememberSafeGround();

        if (PlayerMotionMath.ShouldRecoverFromFall(GlobalPosition.Y, FallRecoveryY))
        {
            RecoverFromFall();
        }

        UpdateCameraOcclusion(dt);
    }

    public void SetCatwalkCamera(bool enabled)
    {
        _catwalkCamera = enabled;
        if (_camera == null)
        {
            return;
        }

        if (enabled)
        {
            _camera.Fov = 76f;
            _cameraDesiredLocal = new Vector3(
                CameraOcclusionMath.CatwalkRestX,
                CameraOcclusionMath.CatwalkRestY,
                CameraOcclusionMath.CatwalkRestZ);
        }
        else
        {
            _camera.Fov = _cameraRestFov;
            _cameraDesiredLocal = _cameraRestPosition;
            _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
        }

        UpdateCameraOcclusion(0f);
    }

    public void RememberSafeGround()
    {
        if (!PlayerMotionMath.ShouldRememberSafeGround(IsOnFloor(), GlobalPosition.Y))
        {
            return;
        }

        _lastSafePosition = GlobalPosition;
    }

    public void PlaceAt(Vector3 position)
    {
        EndVault();
        GlobalPosition = position;
        Velocity = Vector3.Zero;
        _lastSafePosition = position;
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
        _pitch = PlayerMotionMath.ClampPitchRadians(_pitch + pitchDelta, MinPitchDegrees, MaxPitchDegrees);
        _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
    }

    private void UpdateSprintToggle()
    {
        if (!Input.IsActionJustPressed("sprint"))
        {
            return;
        }

        _sprinting = PlayerMotionMath.ToggleSprint(_sprinting);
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
            if (node is not GreyboxInteractable interactable || !interactable.CanUse)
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
        EndVault();
        GlobalPosition = _lastSafePosition.Y > FallRecoveryY ? _lastSafePosition : RespawnPosition;
        Velocity = Vector3.Zero;
        GD.Print("The Unbinding: recovered from a fall. Story mode keeps the path forgiving.");
    }

    private void UpdateCatwalkCamera(float dt)
    {
        if (!_catwalkCamera || _camera == null)
        {
            return;
        }

        _swayTime += dt;
        var sway = Mathf.Sin(_swayTime * 1.15f) * 0.035f;
        _cameraPivot.Rotation = new Vector3(_pitch, 0f, sway);
    }

    /// <summary>
    /// Sphere-casts from the look pivot toward the desired camera seat.
    /// Walls and props pull the camera in; the captain, companions, and areas do not.
    /// </summary>
    private void UpdateCameraOcclusion(float dt)
    {
        if (_camera == null)
        {
            return;
        }

        var desiredDistance = _cameraDesiredLocal.Length();
        var obstructed = false;
        var hitDistance = desiredDistance;
        ProbeCameraOcclusion(desiredDistance, ref obstructed, ref hitDistance);

        var target = CameraOcclusionMath.TargetDistance(desiredDistance, obstructed, hitDistance);
        _cameraDistance = CameraOcclusionMath.SmoothDistance(_cameraDistance, target, dt);
        ApplyCameraDistance();
        ResolveCameraOverlap();
    }

    private void ApplyCameraDistance()
    {
        if (_camera == null)
        {
            return;
        }

        CameraOcclusionMath.LocalOffset(
            _cameraDesiredLocal.X,
            _cameraDesiredLocal.Y,
            _cameraDesiredLocal.Z,
            _cameraDistance,
            out var x,
            out var y,
            out var z);

        if (CameraOcclusionMath.ShouldReframe(_cameraDistance))
        {
            y = CameraOcclusionMath.CloseCameraHeight(y);
            _camera.Position = new Vector3(x, y, z);
            var lookAt = GlobalPosition + Vector3.Up * 1.25f - GlobalTransform.Basis.Z * 1.6f;
            _camera.LookAt(lookAt, Vector3.Up);
            return;
        }

        _camera.Position = new Vector3(x, y, z);
        _camera.Rotation = _cameraRestRotation;
    }

    /// <summary>
    /// If the seated camera still overlaps a wall, step in until the lens is clear.
    /// </summary>
    private void ResolveCameraOverlap()
    {
        if (_camera == null)
        {
            return;
        }

        var world = GetWorld3D();
        if (world == null)
        {
            return;
        }

        var space = world.DirectSpaceState;
        var probe = _cameraProbe ??= new SphereShape3D { Radius = CameraOcclusionMath.ProbeRadius };
        var exclude = BuildCameraExclude();

        for (var step = 0; step < 8; step++)
        {
            var query = new PhysicsShapeQueryParameters3D
            {
                Shape = probe,
                Transform = new Transform3D(Basis.Identity, _camera.GlobalPosition),
CollisionMask = _vaulting ? _vaultSavedMask : CollisionMask,
                Exclude = exclude,
                CollideWithAreas = false,
                CollideWithBodies = true,
                Margin = 0.02f
            };

            if (!HasBlockingOverlap(space.IntersectShape(query, 8)))
            {
                return;
            }

            var next = Mathf.Max(CameraOcclusionMath.MinDistance, _cameraDistance - 0.12f);
            if (next >= _cameraDistance - 0.0001f)
            {
                return;
            }

            _cameraDistance = next;
            ApplyCameraDistance();
        }
    }

    private void ProbeCameraOcclusion(float desiredDistance, ref bool obstructed, ref float hitDistance)
    {
        if (desiredDistance <= 0.001f)
        {
            return;
        }

        var world = GetWorld3D();
        if (world == null)
        {
            return;
        }

        var space = world.DirectSpaceState;
        var from = _cameraPivot.GlobalPosition;
        var to = _cameraPivot.ToGlobal(_cameraDesiredLocal);
        var motion = to - from;
        var exclude = BuildCameraExclude();
        var probe = _cameraProbe ??= new SphereShape3D { Radius = CameraOcclusionMath.ProbeRadius };

        var startQuery = new PhysicsShapeQueryParameters3D
        {
            Shape = probe,
            Transform = new Transform3D(Basis.Identity, from),
            CollisionMask = CollisionMask,
            Exclude = exclude,
            CollideWithAreas = false,
            CollideWithBodies = true,
            Margin = 0.02f
        };

        if (HasBlockingOverlap(space.IntersectShape(startQuery, 8)))
        {
            obstructed = true;
            hitDistance = 0f;
            return;
        }

        var castQuery = new PhysicsShapeQueryParameters3D
        {
            Shape = probe,
            Transform = new Transform3D(Basis.Identity, from),
            Motion = motion,
            CollisionMask = CollisionMask,
            Exclude = exclude,
            CollideWithAreas = false,
            CollideWithBodies = true,
            Margin = 0.02f
        };

        var fractions = space.CastMotion(castQuery);
        if (fractions.Length > 0 && fractions[0] < 0.999f)
        {
            obstructed = true;
            hitDistance = desiredDistance * fractions[0];
        }
    }

    private Godot.Collections.Array<Rid> BuildCameraExclude()
    {
        var exclude = new Godot.Collections.Array<Rid> { GetRid() };
        CollectCollisionRids(this, exclude);

        var tree = GetTree();
        if (tree == null)
        {
            return exclude;
        }

        CollectGroupedCollisionRids(tree, "companion", exclude);
        CollectGroupedCollisionRids(tree, "companion_orin", exclude);
        CollectGroupedCollisionRids(tree, "companion_vesper", exclude);

        foreach (var node in tree.GetNodesInGroup("camera_ignore"))
        {
            if (node is Node ignored)
            {
                CollectCollisionRids(ignored, exclude);
            }
        }

        return exclude;
    }

    private static void CollectGroupedCollisionRids(SceneTree tree, string group, Godot.Collections.Array<Rid> exclude)
    {
        foreach (var node in tree.GetNodesInGroup(group))
        {
            if (node is Node companion)
            {
                CollectCollisionRids(companion, exclude);
            }
        }
    }

    private bool IsCompanionNode(Node node)
    {
        return node.IsInGroup("companion")
            || node.IsInGroup("companion_orin")
            || node.IsInGroup("companion_vesper")
            || HasGroupedAncestor(node, "companion")
            || HasGroupedAncestor(node, "companion_orin")
            || HasGroupedAncestor(node, "companion_vesper");
    }

    private static void CollectCollisionRids(Node node, Godot.Collections.Array<Rid> exclude)
    {
        if (node is CollisionObject3D body)
        {
            var rid = body.GetRid();
            if (!exclude.Contains(rid))
            {
                exclude.Add(rid);
            }
        }

        foreach (var child in node.GetChildren())
        {
            CollectCollisionRids(child, exclude);
        }
    }

    private bool HasBlockingOverlap(Godot.Collections.Array<Godot.Collections.Dictionary> hits)
    {
        foreach (var hit in hits)
        {
            if (!hit.ContainsKey("collider"))
            {
                continue;
            }

            if (ColliderOccludesCamera(hit["collider"].AsGodotObject()))
            {
                return true;
            }
        }

        return false;
    }

    private bool ColliderOccludesCamera(GodotObject? collider)
    {
        if (collider is not Node node)
        {
            return collider != null;
        }

        var playerOwned = node == this || IsAncestorOf(node) || node.IsInGroup("player") || HasGroupedAncestor(node, "player");
        var companion = IsCompanionNode(node);
        var areaOrTrigger = node is Area3D || HasAreaAncestor(node);
        var cameraIgnore = node.IsInGroup("camera_ignore") || HasGroupedAncestor(node, "camera_ignore");
        return CameraOcclusionMath.ShouldOcclude(playerOwned, companion, areaOrTrigger, cameraIgnore);
    }

    private static bool HasGroupedAncestor(Node node, string group)
    {
        var current = node.GetParent();
        while (current != null)
        {
            if (current.IsInGroup(group))
            {
                return true;
            }

            current = current.GetParent();
        }

        return false;
    }

    private static bool HasAreaAncestor(Node node)
    {
        var current = node.GetParent();
        while (current != null)
        {
            if (current is Area3D)
            {
                return true;
            }

            current = current.GetParent();
        }

        return false;
    }

    private void TryBeginAutoVault()
    {
        if (!IsOnFloor())
        {
            return;
        }

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        if (input.Length() < 0.28f)
        {
            return;
        }

        var forward = (GlobalTransform.Basis * new Vector3(input.X, 0f, input.Y)).Normalized();
        if (TryVaultCrate(forward) || TryVaultGap(forward))
        {
            return;
        }
    }

    private bool TryVaultCrate(Vector3 forward)
    {
        var space = GetWorld3D().DirectSpaceState;
        var from = GlobalPosition + new Vector3(0f, 0.42f, 0f);
        var to = from + forward * 1.55f;
        var query = PhysicsRayQueryParameters3D.Create(from, to);
        query.Exclude = [GetRid()];
        var hit = space.IntersectRay(query);
        if (hit.Count == 0)
        {
            return false;
        }

        var collider = hit["collider"].AsGodotObject() as Node3D;
        if (collider == null || !collider.IsInGroup("vaultable"))
        {
            return false;
        }

        var land = collider.GlobalPosition + forward * 1.85f;
        land.Y = GlobalPosition.Y;
        if (!HasFloorNear(land))
        {
            land = collider.GlobalPosition + forward * 1.45f;
            land.Y = GlobalPosition.Y;
        }

        BeginVault(land);
        GD.Print("The Unbinding: auto-vaulted a low crate.");
        return true;
    }

    private bool TryVaultGap(Vector3 forward)
    {
        var ahead = GlobalPosition + forward * 0.85f;
        if (HasFloorNear(ahead))
        {
            return false;
        }

        for (var distance = 1.35f; distance <= 2.6f; distance += 0.25f)
        {
            var land = GlobalPosition + forward * distance;
            land.Y = GlobalPosition.Y;
            if (!HasFloorNear(land))
            {
                continue;
            }

            BeginVault(land);
            GD.Print("The Unbinding: auto-vaulted a small catwalk gap.");
            return true;
        }

        return false;
    }

    private bool HasFloorNear(Vector3 point)
    {
        var space = GetWorld3D().DirectSpaceState;
        var from = point + new Vector3(0f, 1.1f, 0f);
        var to = point + new Vector3(0f, -1.4f, 0f);
        var query = PhysicsRayQueryParameters3D.Create(from, to);
        query.Exclude = [GetRid()];
        var hit = space.IntersectRay(query);
        if (hit.Count == 0)
        {
            return false;
        }

        var collider = hit["collider"].AsGodotObject() as Node;
        return collider == null || !collider.IsInGroup("vaultable");
    }

    private void BeginVault(Vector3 land)
    {
        _vaulting = true;
        _vaultElapsed = 0f;
        _vaultFrom = GlobalPosition;
        _vaultTo = land;
        Velocity = Vector3.Zero;
        _vaultSavedLayer = CollisionLayer;
        _vaultSavedMask = CollisionMask;
        CollisionLayer = 0;
        CollisionMask = 0;
    }

    /// <summary>
    /// Stops any vault in progress and gives the body its collision back.
    /// Story teleports and fall recovery can cut a vault short, and without this
    /// the captain would keep zero collision and drop through every floor.
    /// </summary>
    private void EndVault()
    {
        if (!_vaulting)
        {
            return;
        }

        _vaulting = false;
        CollisionLayer = _vaultSavedLayer;
        CollisionMask = _vaultSavedMask;
    }

    private void UpdateVault(float dt)
    {
        _vaultElapsed += dt;
        var t = PlayerMotionMath.VaultProgress(_vaultElapsed, VaultSeconds);
        var eased = PlayerMotionMath.SmoothStep(t);
        var position = _vaultFrom.Lerp(_vaultTo, eased);
        position.Y += PlayerMotionMath.VaultHeightOffset(t);
        GlobalPosition = position;
        Velocity = Vector3.Zero;

        if (t < 1f)
        {
            return;
        }

        FinishVault();
    }

    private void FinishVault()
    {
        EndVault();
        GlobalPosition = _vaultTo;
        Velocity = Vector3.Zero;
        _lastSafePosition = _vaultTo;
    }
}
