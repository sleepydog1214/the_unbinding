using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 2: a forgiving catwalk chase, the sail-boom set piece, and a forked
/// crossing that always reaches Berth Nine. Scene 3 boarding stays out of scope.
/// </summary>
public partial class Scene2Director : Node3D
{
    private enum Phase
    {
        Waiting,
        Chase,
        Crane,
        Fork,
        Riding,
        Drawbridge,
        Complete
    }

    private Phase _phase = Phase.Waiting;
    private PlayerController? _player;
    private HudController? _hud;
    private Camera3D? _playerCamera;
    private Camera3D? _rideCamera;
    private CompanionFollower? _companion;
    private StoryInteractable? _pulley;
    private StoryInteractable? _trolley;
    private StoryInteractable? _winch;
    private Node3D? _sailBoom;
    private Node3D? _drawbridge;
    private readonly System.Collections.Generic.List<Node3D> _chase = [];
    private Node3D? _scoutA;
    private Node3D? _scoutB;
    private Node3D? _vane;
    private bool _craneCleared;
    private bool _bridgeLowered;
    private bool _bridgeRaised;
    private bool _verify;
    private string _verifyRoute = "trolley";
    private bool _craneHintShown;
    private float _bridgeSettle;
    private float _verifySafeWait;
    private float _rideElapsed;
    private Vector3 _rideFrom;
    private Vector3 _rideTo;
    private const float RideSeconds = 3.4f;

    public override void _Ready()
    {
        AddToGroup("scene2");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        if (_phase is Phase.Waiting or Phase.Complete)
        {
            if (_phase == Phase.Complete
                && _verify
                && OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") != "1"
                && OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") != "1"
                && OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") != "1")
            {
                UpdateVerifySafeArrival(dt);
            }

            return;
        }

        if (_phase == Phase.Riding)
        {
            UpdateRide(dt);
            return;
        }

        _bridgeSettle = Mathf.Max(0f, _bridgeSettle - dt);
        UpdateChase(dt);
        UpdateStoryPrompts();
        TryEnableSetPieces();
        TryFinishLanding();

        if (_verify)
        {
            UpdateVerify();
        }
    }

    public void BeginFromAlley()
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _phase = Phase.Chase;
        _player?.SetCatwalkCamera(true);
        if (_player != null)
        {
            var start = _player.GlobalPosition;
            start.X = 0f;
            _player.PlaceAt(start);
            FaceToward(_player, start + new Vector3(0f, 0f, -8f));
            _companion?.SnapToTarget();
        }

        SpawnChase();
        SpawnCraneScouts();
        _hud?.ShowFeedback("The Syndicate gives chase across the swaying catwalks.");
        GD.Print("The Unbinding: Scene 2 chase begins on the swaying catwalks.");
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _companion = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _playerCamera = _player?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");
        _pulley = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/CranePulley");
        _trolley = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/ZipTrolley");
        _winch = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/DrawbridgeWinch");
        _sailBoom = GetNodeOrNull<Node3D>("../GreyboxLevel/SailBoom");
        _drawbridge = GetNodeOrNull<Node3D>("../GreyboxLevel/Drawbridge");

        if (_pulley != null)
        {
            _pulley.Activated -= OnPulleyUsed;
            _pulley.Activated += OnPulleyUsed;
        }

        if (_trolley != null)
        {
            _trolley.Activated -= OnTrolleyUsed;
            _trolley.Activated += OnTrolleyUsed;
        }

        if (_winch != null)
        {
            _winch.Activated -= OnWinchUsed;
            _winch.Activated += OnWinchUsed;
        }

        _verify = OS.GetEnvironment("UNBINDING_VERIFY_SCENE2") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") == "1";
        var route = OS.GetEnvironment("UNBINDING_VERIFY_ROUTE");
        if (!string.IsNullOrEmpty(route))
        {
            _verifyRoute = route;
        }
    }

    private void SpawnChase()
    {
        _vane = SpawnFigure("ChaseVane", "Captain Vane", new Vector3(-1.4f, 0f, -12.4f), new Color(0.55f, 0.18f, 0.16f), 1.9f);
        _chase.Add(_vane);
        _chase.Add(SpawnFigure("ChaseScoutA", "Syndicate Scout", new Vector3(1.3f, 0f, -11.8f), new Color(0.32f, 0.28f, 0.24f), 1.7f));
        _chase.Add(SpawnFigure("ChaseScoutB", "Syndicate Scout", new Vector3(0.1f, 0f, -11.2f), new Color(0.28f, 0.26f, 0.22f), 1.65f));
    }

    private void SpawnCraneScouts()
    {
        _scoutA = SpawnFigure("BoomScoutA", "Syndicate Scout", new Vector3(-0.7f, 0f, -28.3f), new Color(0.34f, 0.26f, 0.22f), 1.7f);
        _scoutB = SpawnFigure("BoomScoutB", "Syndicate Scout", new Vector3(0.75f, 0f, -28.5f), new Color(0.3f, 0.27f, 0.23f), 1.68f);
    }

    private Node3D SpawnFigure(string name, string label, Vector3 position, Color color, float height)
    {
        var figure = new Node3D { Name = name, Position = position };
        var material = new StandardMaterial3D
        {
            AlbedoColor = color,
            Roughness = 0.55f,
            Metallic = 0.12f
        };
        figure.AddChild(new MeshInstance3D
        {
            Name = "Body",
            Mesh = new CapsuleMesh { Radius = 0.32f, Height = height },
            MaterialOverride = material,
            Position = new Vector3(0f, height * 0.5f, 0f)
        });
        figure.AddChild(new MeshInstance3D
        {
            Name = "Head",
            Mesh = new SphereMesh { Radius = 0.2f, Height = 0.4f },
            MaterialOverride = material,
            Position = new Vector3(0f, height + 0.08f, 0f)
        });
        figure.AddChild(new Label3D
        {
            Name = "NameLabel",
            Text = label,
            Position = new Vector3(0f, height + 0.45f, 0f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(figure);
        return figure;
    }

    private void UpdateChase(float dt)
    {
        if (_player == null || _phase == Phase.Complete)
        {
            return;
        }

        foreach (var figure in _chase)
        {
            if (figure == null || !GodotObject.IsInstanceValid(figure))
            {
                continue;
            }

            if (_bridgeRaised && figure.GlobalPosition.Z < -49.2f)
            {
                continue;
            }

            var target = _player.GlobalPosition + new Vector3(0f, 0f, 3.4f);
            target.Y = 0f;
            if (_player.GlobalPosition.Z < -46.5f && !_bridgeLowered && _phase != Phase.Riding)
            {
                target = new Vector3(Mathf.Clamp(figure.GlobalPosition.X, -4.5f, 4.5f), 0f, -44.6f);
            }

            var toTarget = target - figure.GlobalPosition;
            toTarget.Y = 0f;
            var distance = toTarget.Length();
            if (distance < 2.3f)
            {
                continue;
            }

            var step = Mathf.Min(distance - 2.2f, 4.7f * dt);
            figure.GlobalPosition += toTarget.Normalized() * step;
            figure.GlobalPosition = new Vector3(figure.GlobalPosition.X, 0f, figure.GlobalPosition.Z);
            FaceToward(figure, _player.GlobalPosition);
        }
    }

    private void TryEnableSetPieces()
    {
        if (_player == null || _phase == Phase.Complete)
        {
            return;
        }

        if (!_craneCleared && _player.GlobalPosition.Z <= -24.2f)
        {
            _phase = Phase.Crane;
            if (_pulley != null)
            {
                _pulley.StoryEnabled = true;
            }
        }

        if (_craneCleared && _player.GlobalPosition.Z <= -40.2f)
        {
            _phase = _phase == Phase.Riding ? _phase : Phase.Fork;
            if (_trolley != null)
            {
                _trolley.StoryEnabled = true;
            }

            if (_winch != null)
            {
                _winch.StoryEnabled = true;
            }
        }
    }

    private void UpdateStoryPrompts()
    {
        if (_player == null || _hud == null || _phase is Phase.Riding or Phase.Complete)
        {
            return;
        }

        if (_phase == Phase.Crane && !_craneCleared && !_craneHintShown && _player.GlobalPosition.Z <= -25.4f)
        {
            _craneHintShown = true;
            _hud.ShowFeedback("The cargo crane blocks the bridge. Use the brass pulley.");
        }
    }

    private void OnPulleyUsed(StoryInteractable _)
    {
        if (_craneCleared)
        {
            return;
        }

        _craneCleared = true;
        SwingSailBoom();
        TumbleScoutsIntoWool();
        _hud?.ShowFeedback("Grab the line! Wait—no, not the wool bales again!");
        GD.Print("The Unbinding: sail-boom swung. Two scouts tumbled harmlessly into wool bales.");
    }

    private void SwingSailBoom()
    {
        if (_sailBoom == null)
        {
            return;
        }

        var boomBody = _sailBoom.GetNodeOrNull<StaticBody3D>("Body");
        DisableBody(boomBody);
        GD.Print(boomBody != null
            ? "The Unbinding: sail-boom collision cleared."
            : "The Unbinding: sail-boom body missing.");
        var tween = CreateTween();
        tween.TweenProperty(_sailBoom, "rotation_degrees:y", 78f, 0.85f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.Out);
        tween.Parallel().TweenProperty(_sailBoom, "position:y", 2.4f, 0.85f);
    }

    private void TumbleScoutsIntoWool()
    {
        TumbleScout(_scoutA, new Vector3(-3.55f, 0.95f, -29.6f));
        TumbleScout(_scoutB, new Vector3(3.55f, 0.95f, -29.6f));
    }

    private void TumbleScout(Node3D? scout, Vector3 wool)
    {
        if (scout == null)
        {
            return;
        }

        var tween = CreateTween();
        tween.TweenProperty(scout, "position", wool, 0.7f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.Out);
        tween.Parallel().TweenProperty(scout, "rotation_degrees:z", scout.Position.X < 0f ? 78f : -78f, 0.7f);
    }

    private void OnTrolleyUsed(StoryInteractable _)
    {
        if (_player == null || _phase == Phase.Riding || _phase == Phase.Complete)
        {
            _trolley?.Rearm();
            return;
        }

        _phase = Phase.Riding;
        _rideElapsed = 0f;
        _rideFrom = _player.GlobalPosition;
        _rideTo = new Vector3(-3.7f, 0.12f, -61.4f);
        _player.SetStoryLocked(true);
        StartRideCamera();
        _hud?.ShowFeedback("The zip-trolley swoops across the harbor gap.");
        GD.Print("The Unbinding: zip-trolley ride started.");
    }

    private void StartRideCamera()
    {
        _rideCamera = new Camera3D
        {
            Name = "TrolleyCamera",
            Fov = 68f,
            Current = true
        };
        AddChild(_rideCamera);
        _rideCamera.GlobalPosition = new Vector3(-9.5f, 6.4f, -46f);
        _rideCamera.LookAt(new Vector3(-2f, 1.2f, -54f), Vector3.Up);
        if (_playerCamera != null)
        {
            _playerCamera.Current = false;
        }
    }

    private void UpdateRide(float dt)
    {
        if (_player == null)
        {
            return;
        }

        _rideElapsed += dt;
        var t = Mathf.Clamp(_rideElapsed / RideSeconds, 0f, 1f);
        var eased = t * t * (3f - 2f * t);
        var position = _rideFrom.Lerp(_rideTo, eased);
        position.Y += Mathf.Sin(t * Mathf.Pi) * 1.6f;
        _player.PlaceAt(position);
        _companion?.SnapToTarget();

        if (_rideCamera != null)
        {
            var camFrom = new Vector3(-9.5f, 6.4f, -46f);
            var camTo = new Vector3(-8.2f, 4.8f, -60.5f);
            _rideCamera.GlobalPosition = camFrom.Lerp(camTo, eased);
            _rideCamera.LookAt(position + new Vector3(1.4f, 1.1f, -2.2f), Vector3.Up);
        }

        if (t < 1f)
        {
            return;
        }

        FinishRide();
    }

    private void FinishRide()
    {
        if (_player == null)
        {
            return;
        }

        _player.PlaceAt(_rideTo);
        _companion?.SnapToTarget();
        if (_rideCamera != null)
        {
            _rideCamera.Current = false;
            _rideCamera.QueueFree();
            _rideCamera = null;
        }

        if (_playerCamera != null)
        {
            _playerCamera.Current = true;
        }

        _player.SetStoryLocked(false);
        _player.SetMouseCaptured(true);
        CompleteAtBerth("trolley", "The zip-trolley lands beside the gangplank. Berth Nine waits ahead.");
    }

    private void OnWinchUsed(StoryInteractable _)
    {
        if (_bridgeLowered)
        {
            return;
        }

        LowerDrawbridge();
        _phase = Phase.Drawbridge;
        _bridgeSettle = 1.15f;
        _hud?.ShowFeedback("The drawbridge settles. Cross to Berth Nine at an easy pace.");
        GD.Print("The Unbinding: drawbridge counterweight released.");
    }

    private void LowerDrawbridge()
    {
        _bridgeLowered = true;
        if (_drawbridge == null)
        {
            GD.Print("The Unbinding: drawbridge missing.");
            return;
        }

        var tween = CreateTween();
        tween.TweenProperty(_drawbridge, "rotation_degrees:x", 0f, 1.05f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += () =>
        {
            if (_drawbridge != null)
            {
                _drawbridge.RotationDegrees = new Vector3(0f, 0f, 0f);
            }
        };
        GD.Print($"The Unbinding: drawbridge lowering from {_drawbridge.RotationDegrees.X:0.0} degrees.");
    }

    private void RaiseDrawbridgeAndStrandVane()
    {
        if (_bridgeRaised || _drawbridge == null)
        {
            return;
        }

        _bridgeRaised = true;
        var tween = CreateTween();
        tween.TweenProperty(_drawbridge, "rotation_degrees:x", 72f, 1.1f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);

        if (_vane != null)
        {
            _vane.GlobalPosition = new Vector3(4.15f, 0f, -47.4f);
            FaceToward(_vane, new Vector3(4.15f, 0f, -60f));
        }

        foreach (var figure in _chase)
        {
            if (figure == _vane)
            {
                continue;
            }

            figure.GlobalPosition = new Vector3(figure.GlobalPosition.X * 0.2f + 3.4f, 0f, -46.8f);
        }

        _hud?.ShowFeedback("Vane is stranded on the far pier. Berth Nine can be explored unhurried.");
        GD.Print("The Unbinding: drawbridge raised. Vane is stranded on the far pier.");
    }

    private void TryFinishLanding()
    {
        if (_player == null || _phase is Phase.Waiting or Phase.Riding or Phase.Complete)
        {
            return;
        }

        var position = _player.GlobalPosition;
        var onDrawbridgeFarSide = _bridgeLowered && position.Z <= -60.6f && position.X >= 2.1f;
        if (onDrawbridgeFarSide)
        {
            RaiseDrawbridgeAndStrandVane();
        }

        var onBerth = position.Z <= -62.2f && position.Y > -1.5f && Mathf.Abs(position.X) <= 8.2f;
        if (!onBerth)
        {
            return;
        }

        if (_bridgeLowered)
        {
            CompleteAtBerth("drawbridge", "Berth Nine. The Lantern waits in the forgotten drydock.");
            return;
        }

        if (position.X <= -1.6f)
        {
            CompleteAtBerth("trolley", "Berth Nine. The Lantern waits in the forgotten drydock.");
        }
    }

    private void CompleteAtBerth(string route, string message)
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        _player?.SetCatwalkCamera(false);
        _hud?.ShowFeedback(message);
        GD.Print("The Unbinding: Scene 2 complete. The captain reached Berth Nine.");
        var scene3 = GetTree().GetFirstNodeInGroup("scene3") as Scene3Director;
        scene3?.BeginFromBerth(route);
        if (_verify
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") != "1"
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") != "1"
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") != "1")
        {
            _verifySafeWait = 2.5f;
        }
    }

    private void UpdateVerifySafeArrival(float dt)
    {
        if (OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") == "1")
        {
            return;
        }

        _verifySafeWait -= dt;
        if (_verifySafeWait > 0f)
        {
            return;
        }

        var safe = _player != null && _player.GlobalPosition.Z <= -60.5f;
        foreach (var figure in _chase)
        {
            if (figure == null || !GodotObject.IsInstanceValid(figure))
            {
                continue;
            }

            GD.Print($"The Unbinding: verify chase {figure.Name} at z={figure.GlobalPosition.Z:0.00}.");
            if (figure.GlobalPosition.Z <= -52f)
            {
                safe = false;
            }
        }

        GD.Print(safe
            ? "The Unbinding: verify Berth Nine stayed safe after arrival."
            : "The Unbinding: verify chase crossed onto Berth Nine after arrival.");
        GetTree().Quit(safe ? 0 : 1);
        _verify = false;
    }

    private void UpdateVerify()
    {
        if (_player == null || _phase is Phase.Waiting or Phase.Riding or Phase.Complete)
        {
            return;
        }

        ReleaseMove();
        var position = _player.GlobalPosition;

        if (!_craneCleared)
        {
            if (position.Z > -25.6f)
            {
                Input.ActionPress("move_forward");
                return;
            }

            if (_pulley != null)
            {
                _player.PlaceAt(new Vector3(0f, 0.12f, -26.1f));
                _pulley.StoryEnabled = true;
                OnPulleyUsed(_pulley);
            }

            return;
        }

        if (_verifyRoute == "drawbridge")
        {
            DriveDrawbridgeVerify(position);
            return;
        }

        DriveTrolleyVerify(position);
    }

    private void DriveTrolleyVerify(Vector3 position)
    {
        if (position.Z > -42.6f)
        {
            Input.ActionPress("move_forward");
            return;
        }

        if (position.X > -3.4f)
        {
            Input.ActionPress("move_left");
            return;
        }

        if (_trolley != null && _phase != Phase.Complete)
        {
            _trolley.StoryEnabled = true;
            OnTrolleyUsed(_trolley);
        }
    }

    private void DriveDrawbridgeVerify(Vector3 position)
    {
        if (!_bridgeLowered)
        {
            if (position.Z > -43.2f)
            {
                Input.ActionPress("move_forward");
                return;
            }

            if (position.X < 3.4f)
            {
                Input.ActionPress("move_right");
                return;
            }

            if (_winch != null)
            {
                _winch.StoryEnabled = true;
                OnWinchUsed(_winch);
            }

            return;
        }

        if (_bridgeSettle > 0f)
        {
            return;
        }

        if (position.Z > -61.4f)
        {
            if (Mathf.Abs(position.X - 4.15f) > 0.35f)
            {
                Input.ActionPress(position.X < 4.15f ? "move_right" : "move_left");
            }

            Input.ActionPress("move_forward");
            return;
        }

        Input.ActionPress("move_left");
        Input.ActionPress("move_forward");
    }

    private static void ReleaseMove()
    {
        Input.ActionRelease("move_forward");
        Input.ActionRelease("move_back");
        Input.ActionRelease("move_left");
        Input.ActionRelease("move_right");
    }

    private static void DisableBody(StaticBody3D? body)
    {
        if (body == null)
        {
            return;
        }

        body.CollisionLayer = 0;
        body.CollisionMask = 0;
        foreach (var child in body.GetChildren())
        {
            if (child is CollisionShape3D shape)
            {
                shape.Disabled = true;
            }
        }
    }

    private static void FaceToward(Node3D node, Vector3 target)
    {
        var look = target - node.GlobalPosition;
        look.Y = 0f;
        if (look.LengthSquared() < 0.001f)
        {
            return;
        }

        node.LookAt(node.GlobalPosition + look, Vector3.Up);
    }
}
