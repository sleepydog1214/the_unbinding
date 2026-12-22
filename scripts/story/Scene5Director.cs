using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 5: forgiving flight through lantern buoys, the closing planar gate,
/// then a calm deck with the Chart Table and a Chapter 2 distress beacon.
/// </summary>
public partial class Scene5Director : Node3D
{
    private enum Phase
    {
        Waiting,
        Flight,
        Jumping,
        AfterJump,
        ChartChat,
        Hub,
        BeaconLocked
    }

    private const float ConfirmCooldownSeconds = 0.4f;
    private const float FlightSpeed = 7.4f;
    private const float LaneHalfWidth = 7.2f;
    private const float SteerSpeed = 3.1f;
    private const float WindPull = 2.15f;
    private const float GateZ = -152f;
    private static readonly Vector3 ShipStart = new(0f, 5.4f, -67.7f);
    private static readonly string[] ShipPartNames =
    [
        "LanternHull", "LanternDeck", "LanternMast", "LanternSail",
        "DeckRailLeft", "DeckRailRight", "DeckRailStern",
        "HullRingA", "HullRingB", "HullRingC",
        "DeckLantern1", "DeckLantern2", "DeckLantern3", "DeckLantern4",
        "DeckLantern1Light", "DeckLantern2Light", "DeckLantern3Light", "DeckLantern4Light",
        "CabinWallLeft", "CabinWallRight", "CabinWallBowPort", "CabinWallBowStarboard", "CabinFloorGlow",
        "HelmAstrolabe", "StarRings", "AstrolabeGlow", "BrambleAlcove", "RearRailRepel",
        "CrewHatch", "LabelHelm"
    ];
    private static readonly float[] BuoyZs = [-80f, -92f, -104f, -116f, -128f, -140f];

    private Phase _phase = Phase.Waiting;
    private PlayerController? _player;
    private HudController? _hud;
    private CompanionFollower? _companion;
    private Scene1Director? _scene1;
    private Scene4Director? _scene4;
    private Camera3D? _playerCamera;
    private Camera3D? _chaseCamera;
    private WorldEnvironment? _worldEnvironment;
    private DirectionalLight3D? _sun;
    private Node3D? _skiff;
    private Node3D? _boarderA;
    private Node3D? _boarderB;
    private Node3D? _gate;
    private MeshInstance3D? _gateRing;
    private MeshInstance3D? _gateGlow;
    private StoryInteractable? _chartRoom;
    private StoryInteractable? _beacon;
    private readonly System.Collections.Generic.List<Node3D> _shipParts = [];
    private readonly System.Collections.Generic.List<Node3D> _buoys = [];
    private readonly bool[] _buoyPassed = new bool[6];
    private Vector3 _shipPos = ShipStart;
    private Vector3 _lastShipPos = ShipStart;
    private float _deckY = 5.4f;
    private float _mouseSteer;
    private float _flightTime;
    private float _jumpElapsed;
    private float _confirmCooldown;
    private bool _awaitingConfirmRelease;
    private string[] _lines = [];
    private int _lineIndex;
    private bool _chartInspected;
    private bool _beaconSeen;
    private bool _beaconRead;
    private bool _verify;
    private float _verifyWait;
    private int _verifyFlavour;
    private bool _hudBound;

    public override void _Ready()
    {
        AddToGroup("scene5");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmCooldown = Mathf.Max(0f, _confirmCooldown - dt);
        RecoverIfOffDeck();

        if (_phase == Phase.Flight)
        {
            UpdateFlight(dt);
        }
        else if (_phase == Phase.Jumping)
        {
            UpdateJump(dt);
        }

        if (_phase is Phase.AfterJump or Phase.ChartChat)
        {
            if (WantsConfirm())
            {
                AdvanceLine();
            }
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_phase != Phase.Flight)
        {
            return;
        }

        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            _mouseSteer = Mathf.Clamp(_mouseSteer + motion.Relative.X * 0.012f, -1f, 1f);
            GetViewport().SetInputAsHandled();
        }
    }

    public void BeginAfterRepel()
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        CollectShipParts();
        _scene4?.SetDeckRecoveryEnabled(false);
        BuildFlightLane();
        StartFlight();
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _companion = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _scene1 = GetTree().GetFirstNodeInGroup("scene1") as Scene1Director;
        _scene4 = GetTree().GetFirstNodeInGroup("scene4") as Scene4Director;
        _playerCamera = _player?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");
        _worldEnvironment = GetNodeOrNull<WorldEnvironment>("../WorldEnvironment");
        _sun = GetNodeOrNull<DirectionalLight3D>("../Sun");
        _skiff = GetTree().Root.FindChild("VaneSkiff", recursive: true, owned: false) as Node3D;
        BindBoarders();

        if (_hud != null && !_hudBound)
        {
            _hudBound = true;
        }

        _verify = OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") == "1";
        if (int.TryParse(OS.GetEnvironment("UNBINDING_VERIFY_SCENE5_FLAVOUR"), out var flavour))
        {
            _verifyFlavour = Mathf.Clamp(flavour, 0, 1);
        }

        if (_verify)
        {
            GD.Print($"The Unbinding: Scene 5 verify mode on, flavour={_verifyFlavour}.");
        }
    }

    private void CollectShipParts()
    {
        _shipParts.Clear();
        var level = GetNodeOrNull<Node3D>("../GreyboxLevel");
        if (level == null)
        {
            return;
        }

        foreach (var name in ShipPartNames)
        {
            var part = level.GetNodeOrNull<Node3D>(name);
            if (part != null)
            {
                _shipParts.Add(part);
            }
        }

        var deck = level.GetNodeOrNull<Node3D>("LanternDeck");
        if (deck != null)
        {
            _deckY = deck.GlobalPosition.Y + 0.08f;
            _shipPos = new Vector3(deck.GlobalPosition.X, _deckY, deck.GlobalPosition.Z);
            _lastShipPos = _shipPos;
        }
    }

    private void BuildFlightLane()
    {
        var lantern = new StandardMaterial3D
        {
            AlbedoColor = new Color(1f, 0.82f, 0.42f),
            EmissionEnabled = true,
            Emission = new Color(1f, 0.74f, 0.3f),
            EmissionEnergyMultiplier = 2.4f
        };
        var wind = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.72f, 0.86f, 1f, 0.22f),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            EmissionEnabled = true,
            Emission = new Color(0.55f, 0.78f, 1f),
            EmissionEnergyMultiplier = 0.8f
        };

        for (var i = 0; i < BuoyZs.Length; i++)
        {
            SpawnBuoy($"LanternBuoyL{i}", new Vector3(-5.4f, 6.3f, BuoyZs[i]), lantern);
            SpawnBuoy($"LanternBuoyR{i}", new Vector3(5.4f, 6.3f, BuoyZs[i]), lantern);
            AddChild(new MeshInstance3D
            {
                Name = $"WindLane{i}",
                Mesh = new BoxMesh { Size = new Vector3(9.6f, 0.08f, 8.4f) },
                MaterialOverride = wind,
                Position = new Vector3(0f, 5.15f, BuoyZs[i])
            });
        }

        AddChild(new Label3D
        {
            Name = "LabelGateRun",
            Text = "Scene 5  Closing Gate",
            Position = new Vector3(0f, 9.4f, -86f),
            FontSize = 28,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });

        BuildPlanarGate();
    }

    private void SpawnBuoy(string name, Vector3 position, Material material)
    {
        var buoy = new Node3D { Name = name, Position = position };
        buoy.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new CylinderMesh { TopRadius = 0.28f, BottomRadius = 0.34f, Height = 0.85f },
            MaterialOverride = material
        });
        buoy.AddChild(new OmniLight3D
        {
            Name = "Light",
            LightColor = new Color(1f, 0.78f, 0.38f),
            LightEnergy = 2.1f,
            OmniRange = 8.5f
        });
        AddChild(buoy);
        _buoys.Add(buoy);
    }

    private void BuildPlanarGate()
    {
        _gate = new Node3D
        {
            Name = "PlanarGate",
            Position = new Vector3(0f, 6.6f, GateZ)
        };
        var cyan = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.28f, 0.86f, 0.95f),
            Metallic = 0.25f,
            Roughness = 0.18f,
            EmissionEnabled = true,
            Emission = new Color(0.22f, 0.82f, 0.95f),
            EmissionEnergyMultiplier = 2.8f
        };
        _gateRing = new MeshInstance3D
        {
            Name = "GateRing",
            Mesh = new TorusMesh { InnerRadius = 5.4f, OuterRadius = 6.35f },
            MaterialOverride = cyan,
            RotationDegrees = new Vector3(90f, 0f, 0f)
        };
        _gateGlow = new MeshInstance3D
        {
            Name = "GateGlow",
            Mesh = new TorusMesh { InnerRadius = 4.7f, OuterRadius = 5.15f },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(0.55f, 0.95f, 1f, 0.35f),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                EmissionEnabled = true,
                Emission = new Color(0.4f, 0.9f, 1f),
                EmissionEnergyMultiplier = 2.2f
            },
            RotationDegrees = new Vector3(90f, 0f, 0f)
        };
        _gate.AddChild(_gateRing);
        _gate.AddChild(_gateGlow);
        _gate.AddChild(new OmniLight3D
        {
            Name = "GateLight",
            LightColor = new Color(0.35f, 0.88f, 1f),
            LightEnergy = 4.2f,
            OmniRange = 22f
        });
        _gate.AddChild(new Label3D
        {
            Name = "GateLabel",
            Text = "Planar gate",
            Position = new Vector3(0f, 7.2f, 0f),
            FontSize = 28,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(0.7f, 0.96f, 1f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.06f, 0.1f, 0.14f)
        });
        AddChild(_gate);
    }

    private void StartFlight()
    {
        _phase = Phase.Flight;
        _player?.SetStoryLocked(true);
        _player?.SetMouseCaptured(true);
        EnableChaseCamera(true);
        _hud?.SetControlHint(
            "Steer The Lantern    A/D or left stick    Mouse nudges    Friendly wind keeps the lane    No crash");
        _hud?.ShowFeedback(
            "Break free of the port. Steer through the lantern buoys. Friendly wind keeps The Lantern aligned.",
            8f);
        GD.Print("The Unbinding: Scene 5 flight begins. Steering stays forgiving and the ship cannot crash.");
        if (_verify)
        {
            _verifyWait = 0.35f;
        }
    }

    private void UpdateFlight(float dt)
    {
        _flightTime += dt;
        _mouseSteer = Mathf.MoveToward(_mouseSteer, 0f, dt * 1.35f);

        var stick = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var steer = Mathf.Clamp(stick.X + _mouseSteer, -1f, 1f);
        var lift = Mathf.Clamp(-stick.Y, -1f, 1f);

        _shipPos.Z -= FlightSpeed * dt;
        _shipPos.X += steer * SteerSpeed * dt;
        _shipPos.X = Mathf.MoveToward(_shipPos.X, 0f, WindPull * dt);
        _shipPos.X = Mathf.Clamp(_shipPos.X, -LaneHalfWidth, LaneHalfWidth);

        var cruiseY = 5.4f + Mathf.Sin(_flightTime * 0.85f) * 0.18f;
        _shipPos.Y += lift * 1.15f * dt;
        _shipPos.Y = Mathf.MoveToward(_shipPos.Y, cruiseY, 1.4f * dt);
        _shipPos.Y = Mathf.Clamp(_shipPos.Y, 4.7f, 6.3f);

        ApplyShipDelta(_shipPos - _lastShipPos);
        _lastShipPos = _shipPos;
        KeepCrewOnDeck();
        UpdateChaseCamera();
        UpdateBuoys();
        UpdateSkiff(dt);
        SpinGate(dt);

        if (_shipPos.Z <= GateZ + 4.2f)
        {
            BeginJump();
        }
    }

    private void ApplyShipDelta(Vector3 delta)
    {
        foreach (var part in _shipParts)
        {
            if (GodotObject.IsInstanceValid(part))
            {
                part.GlobalPosition += delta;
            }
        }
    }

    private void KeepCrewOnDeck()
    {
        if (_player != null)
        {
            var stand = _player.GlobalPosition;
            stand.X = _shipPos.X;
            stand.Y = _shipPos.Y;
            stand.Z = _shipPos.Z + 0.3f;
            _player.PlaceAt(stand);
        }

        _companion?.SnapToTarget();
    }

    private void UpdateBuoys()
    {
        for (var i = 0; i < BuoyZs.Length; i++)
        {
            if (_buoyPassed[i] || _shipPos.Z > BuoyZs[i])
            {
                continue;
            }

            _buoyPassed[i] = true;
            GD.Print($"The Unbinding: The Lantern flew through lantern buoy pair {i + 1}.");
            if (_verify)
            {
                LogBoarderSkiffFollow();
            }
            if (i == 0)
            {
                _hud?.ShowFeedback("Lantern buoys mark a wide lane. Vane’s skiff is already falling behind.", 5.5f);
            }
        }
    }

    private void UpdateSkiff(float dt)
    {
        _skiff ??= GetTree().Root.FindChild("VaneSkiff", recursive: true, owned: false) as Node3D;
        if (_skiff == null)
        {
            return;
        }

        var before = _skiff.GlobalPosition;
        var behind = before;
        behind.Z += 2.4f * dt;
        behind.Y = Mathf.MoveToward(behind.Y, 1.1f, dt * 0.4f);
        _skiff.GlobalPosition = behind;
        KeepBoardersWithSkiff(behind - before);
    }

    private void BindBoarders()
    {
        _boarderA ??= GetTree().Root.FindChild("BoarderA", recursive: true, owned: false) as Node3D;
        _boarderB ??= GetTree().Root.FindChild("BoarderB", recursive: true, owned: false) as Node3D;
    }

    private void LogBoarderSkiffFollow()
    {
        BindBoarders();
        if (_skiff == null || _boarderA == null || _boarderB == null)
        {
            GD.Print("The Unbinding: Scene 5 verify could not find the skiff or boarders.");
            return;
        }

        var closeA = _boarderA.GlobalPosition.DistanceTo(_skiff.GlobalPosition) < 2.4f;
        var closeB = _boarderB.GlobalPosition.DistanceTo(_skiff.GlobalPosition) < 2.4f;
        GD.Print(closeA && closeB
            ? "The Unbinding: boarders stayed with Vane’s skiff as it fell behind."
            : $"The Unbinding: boarders detached from the skiff. A={_boarderA.GlobalPosition} B={_boarderB.GlobalPosition} skiff={_skiff.GlobalPosition}");
    }

    private void KeepBoardersWithSkiff(Vector3 delta)
    {
        BindBoarders();
        if (_boarderA != null && GodotObject.IsInstanceValid(_boarderA))
        {
            _boarderA.GlobalPosition += delta;
        }

        if (_boarderB != null && GodotObject.IsInstanceValid(_boarderB))
        {
            _boarderB.GlobalPosition += delta;
        }
    }

    private void SpinGate(float dt)
    {
        _gateRing?.RotateZ(dt * 0.55f);
        _gateGlow?.RotateZ(-dt * 0.35f);
    }

    private void BeginJump()
    {
        if (_phase != Phase.Flight)
        {
            return;
        }

        _phase = Phase.Jumping;
        _jumpElapsed = 0f;
        _shipPos.X = 0f;
        ApplyShipDelta(_shipPos - _lastShipPos);
        _lastShipPos = _shipPos;
        KeepCrewOnDeck();
        SpawnGoldenDust();
        _hud?.ShowFeedback("The gate ring shimmers. The Lantern slips through in golden dust.", 6f);
        GD.Print("The Unbinding: The Lantern slips through the planar gate.");
    }

    private void UpdateJump(float dt)
    {
        _jumpElapsed += dt;
        _shipPos.Z -= FlightSpeed * 0.85f * dt;
        _shipPos.X = Mathf.MoveToward(_shipPos.X, 0f, 4f * dt);
        ApplyShipDelta(_shipPos - _lastShipPos);
        _lastShipPos = _shipPos;
        KeepCrewOnDeck();
        UpdateChaseCamera();
        SpinGate(dt);

        if (_gate != null)
        {
            var close = Mathf.Clamp((_jumpElapsed - 0.7f) / 1.3f, 0f, 1f);
            _gate.Scale = Vector3.One * Mathf.Max(0.04f, 1f - close);
        }

        if (_jumpElapsed >= 2.15f)
        {
            FinishJump();
        }
    }

    private void FinishJump()
    {
        if (_phase != Phase.Jumping)
        {
            return;
        }

        if (_gate != null)
        {
            _gate.Visible = false;
        }

        if (_skiff != null)
        {
            _skiff.Visible = false;
        }

        BindBoarders();
        if (_boarderA != null)
        {
            _boarderA.Visible = false;
        }

        if (_boarderB != null)
        {
            _boarderB.Visible = false;
        }

        ApplyStarlitMist();
        HidePortLabels();
        EnableChaseCamera(false);
        SpawnHubPieces();
        SpawnStarfield();
        _phase = Phase.AfterJump;
        _lineIndex = 0;
        _lines =
        [
            "The portal closes. The Syndicate is left behind.",
            "Well flown, Captain. Only three minor structural complaints—none of which I shall mention until after tea.",
            "The Chart Table is ready, and a faint distress beacon points toward the Sunken Library."
        ];
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print("The Unbinding: planar jump complete. The gate is closed and the Syndicate is stranded.");
        if (_verify)
        {
            _verifyWait = 0.4f;
        }
    }

    private void SpawnGoldenDust()
    {
        var dust = new StandardMaterial3D
        {
            AlbedoColor = new Color(1f, 0.86f, 0.42f, 0.7f),
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            EmissionEnabled = true,
            Emission = new Color(1f, 0.8f, 0.32f),
            EmissionEnergyMultiplier = 2.6f
        };
        for (var i = 0; i < 10; i++)
        {
            var mote = new MeshInstance3D
            {
                Name = $"GoldenDust{i}",
                Mesh = new SphereMesh { Radius = 0.12f, Height = 0.24f },
                MaterialOverride = dust,
                Position = _shipPos + new Vector3((i % 5) * 0.45f - 0.9f, 0.6f + (i % 3) * 0.25f, -1.2f - i * 0.18f)
            };
            AddChild(mote);
            var tween = CreateTween();
            tween.TweenProperty(mote, "position", mote.Position + new Vector3(0f, 0.8f, -2.4f), 1.6f);
            tween.Parallel().TweenProperty(mote, "scale", Vector3.One * 0.2f, 1.6f);
        }
    }

    private void ApplyStarlitMist()
    {
        _worldEnvironment ??= GetNodeOrNull<WorldEnvironment>("../WorldEnvironment")
            ?? GetTree().Root.FindChild("WorldEnvironment", recursive: true, owned: false) as WorldEnvironment;
        _sun ??= GetNodeOrNull<DirectionalLight3D>("../Sun")
            ?? GetTree().Root.FindChild("Sun", recursive: true, owned: false) as DirectionalLight3D;

        if (_worldEnvironment?.Environment != null)
        {
            var env = (Environment)_worldEnvironment.Environment.Duplicate();
            env.BackgroundMode = Environment.BGMode.Color;
            env.BackgroundColor = new Color(0.03f, 0.04f, 0.09f);
            env.AmbientLightColor = new Color(0.38f, 0.46f, 0.7f);
            env.AmbientLightEnergy = 0.36f;
            env.FogEnabled = true;
            env.FogLightColor = new Color(0.22f, 0.28f, 0.46f);
            env.FogDensity = 0.028f;
            env.GlowEnabled = true;
            _worldEnvironment.Environment = env;
        }

        if (_sun != null)
        {
            _sun.LightColor = new Color(0.62f, 0.72f, 0.95f);
            _sun.LightEnergy = 0.22f;
        }

        GD.Print("The Unbinding: calm starlit mist settles around The Lantern.");
    }

    private void HidePortLabels()
    {
        var level = GetNodeOrNull<Node3D>("../GreyboxLevel");
        if (level == null)
        {
            return;
        }

        foreach (var name in new[]
                 {
                     "LabelAlley", "LabelCatwalk", "LabelCrane", "LabelFork", "LabelBerth", "LabelHelm", "CrewHatch"
                 })
        {
            var label = level.GetNodeOrNull<Node3D>(name);
            if (label != null)
            {
                label.Visible = false;
            }
        }
    }

    private void SpawnStarfield()
    {
        var star = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.92f, 0.94f, 1f),
            EmissionEnabled = true,
            Emission = new Color(0.85f, 0.9f, 1f),
            EmissionEnergyMultiplier = 2.8f
        };
        for (var i = 0; i < 28; i++)
        {
            var angle = i * 0.73f;
            AddChild(new MeshInstance3D
            {
                Name = $"Star{i}",
                Mesh = new SphereMesh { Radius = 0.08f + (i % 3) * 0.03f, Height = 0.2f },
                MaterialOverride = star,
                Position = _shipPos + new Vector3(
                    Mathf.Cos(angle) * (10f + i % 5),
                    6.5f + (i % 7) * 0.7f,
                    Mathf.Sin(angle) * (12f + i % 4) - 4f)
            });
        }
    }

    private void SpawnHubPieces()
    {
        var brass = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.72f, 0.55f, 0.24f),
            Metallic = 0.45f,
            Roughness = 0.32f
        };
        var chartPos = new Vector3(_shipPos.X - 0.78f, _shipPos.Y, _shipPos.Z + 1.15f);
        var beaconPos = new Vector3(_shipPos.X + 0.82f, _shipPos.Y, _shipPos.Z - 0.85f);

        _chartRoom = MakeStoryPiece(
            "ChartRoom",
            chartPos,
            "Inspect the Chart Room",
            "The Chart Table waits under a quiet lamp.",
            brass,
            new Vector3(0.95f, 0.72f, 0.7f),
            "Chart Room");
        _chartRoom.Activated += OnChartRoomUsed;

        var beaconMat = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.95f, 0.42f, 0.38f),
            EmissionEnabled = true,
            Emission = new Color(1f, 0.38f, 0.32f),
            EmissionEnergyMultiplier = 2.4f
        };
        _beacon = MakeStoryPiece(
            "DistressBeacon",
            beaconPos,
            "Read the distress beacon",
            "A faint beacon points toward Chapter 2, The Sunken Library.",
            beaconMat,
            new Vector3(0.42f, 1.35f, 0.42f),
            "Distress beacon");
        _beacon.Activated += OnBeaconUsed;
        _beacon.AddChild(new OmniLight3D
        {
            Name = "BeaconLight",
            Position = new Vector3(0f, 1.45f, 0f),
            LightColor = new Color(1f, 0.42f, 0.36f),
            LightEnergy = 2.6f,
            OmniRange = 6.5f
        });

        AddChild(new Label3D
        {
            Name = "LabelChartHub",
            Text = "Chart Table  ·  Sunken Library beacon",
            Position = _shipPos + new Vector3(0f, 2.4f, 0.2f),
            FontSize = 24,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(0.86f, 0.92f, 1f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.06f, 0.08f, 0.12f)
        });
    }

    private StoryInteractable MakeStoryPiece(
        string name,
        Vector3 position,
        string prompt,
        string feedback,
        Material material,
        Vector3 size,
        string label)
    {
        var piece = new StoryInteractable
        {
            Name = name,
            Position = position,
            Prompt = prompt,
            Feedback = feedback,
            InteractRange = 5.4f,
            StoryEnabled = false
        };
        var body = new StaticBody3D { Name = "Body" };
        body.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material,
            Position = new Vector3(0f, size.Y * 0.5f, 0f)
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = new Vector3(0f, size.Y * 0.5f, 0f)
        });
        piece.AddChild(body);
        piece.AddChild(new Label3D
        {
            Name = "UseLabel",
            Text = label,
            Position = new Vector3(0f, size.Y + 0.45f, 0f),
            FontSize = 22,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(piece);
        return piece;
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.ChartChat
            ? "Bramble"
            : _lineIndex == 0 && _phase == Phase.AfterJump
                ? "The Lantern"
                : "Bramble";
        _hud?.ShowDialogueLine(speaker, _lines[_lineIndex], "Space  /  Click  /  A     Continue");
        _player?.SetMouseCaptured(false);
        _player?.SetStoryLocked(true);
    }

    private void AdvanceLine()
    {
        _lineIndex++;
        ArmConfirmGate();
        if (_lineIndex < _lines.Length)
        {
            ShowCurrentLine();
            return;
        }

        if (_phase == Phase.AfterJump)
        {
            EnterHub();
            return;
        }

        if (_phase == Phase.ChartChat)
        {
            EnterHub();
        }
    }

    private void EnterHub()
    {
        _phase = Phase.Hub;
        _hud?.HideDialogue();
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        _hud?.SetControlHint(
            "WASD move   Mouse / right stick look   Shift or L1 sprint toggle   Space jump   E or X interact   Space / click / A confirm   Esc free cursor");
        if (_chartRoom != null)
        {
            _chartRoom.StoryEnabled = true;
            _chartRoom.Rearm();
        }

        if (_beacon != null)
        {
            _beacon.StoryEnabled = true;
            _beacon.Rearm();
            _beacon.Prompt = _scene1?.ChoseDirectPragmatic == true || _beaconRead
                ? "Lock in the distress beacon"
                : "Read the distress beacon";
        }

        KeepCrewOnDeck();
        _companion?.SnapToTarget();
        _hud?.ShowFeedback(
            "Walk the quiet deck. The Chart Room is optional. The distress beacon points to The Sunken Library. Chapter 2 stays ahead.",
            8.5f);
        GD.Print("The Unbinding: deck control returns. Chart Table and Chapter 2 beacon are ready.");
        if (_verify)
        {
            _verifyWait = 0.35f;
        }
    }

    private void OnChartRoomUsed(StoryInteractable _)
    {
        if (_phase != Phase.Hub)
        {
            _chartRoom?.Rearm();
            return;
        }

        _chartInspected = true;
        _phase = Phase.ChartChat;
        _lineIndex = 0;
        var explorer = _scene1?.ChoseCuriousExplorer == true;
        _lines = explorer
            ?
            [
                "The Chart Room is small, brass, and still warm from the jump.",
                "The Unbinding was not a storm, Captain. The old network came apart, and the realms drifted.",
                "This table can still find a heading. The Sunken Library is calling, if you wish to listen."
            ]
            :
            [
                "The Chart Table shows a quiet mist and one faint heading.",
                "Bramble taps the glass. The Sunken Library can wait until you are ready."
            ];
        ShowCurrentLine();
        ArmConfirmGate();
        _hud?.ShowJournalNote(explorer
            ? "Codex: The Unbinding broke the old network. The Chart Table still finds a heading."
            : "Chart Room: a faint heading points toward The Sunken Library.");
        GD.Print("The Unbinding: Chart Room inspected. Optional flavour, progress stays open.");
    }

    private void OnBeaconUsed(StoryInteractable _)
    {
        if (_phase is not (Phase.Hub or Phase.BeaconLocked))
        {
            _beacon?.Rearm();
            return;
        }

        _beaconSeen = true;
        var pragmatic = _scene1?.ChoseDirectPragmatic == true;
        if (pragmatic || _beaconRead || (_verify && _verifyFlavour == 1))
        {
            LockBeacon();
            return;
        }

        _beaconRead = true;
        _beacon?.Rearm();
        _hud?.ShowJournalNote("Distress beacon: Chapter 2, The Sunken Library. The heading can wait.");
        _hud?.ShowFeedback(
            "The faint beacon points to Chapter 2, The Sunken Library. Chapter 1 can rest here. Locking the heading is optional.",
            8f);
        GD.Print("The Unbinding: distress beacon read. Chapter 2 is not built. Progress stays open.");
        if (_beacon != null)
        {
            _beacon.Prompt = "Lock in the distress beacon";
        }
    }

    private void LockBeacon()
    {
        _phase = Phase.BeaconLocked;
        _beaconSeen = true;
        if (_beacon != null)
        {
            _beacon.StoryEnabled = false;
        }

        _hud?.ShowJournalNote("Beacon locked: Chapter 2, The Sunken Library. The next chapter is not underway yet.");
        _hud?.ShowFeedback(
            "The distress beacon is locked on The Sunken Library. Chapter 1 ends here. Chapter 2 is not built yet.",
            9f);
        GD.Print("The Unbinding: distress beacon locked. Chapter 1 ends with the heading set. Chapter 2 is out of scope.");
        if (_verify)
        {
            FinishVerify();
        }
    }

    private void EnableChaseCamera(bool enabled)
    {
        if (enabled)
        {
            if (_chaseCamera == null)
            {
                _chaseCamera = new Camera3D
                {
                    Name = "ChaseCamera",
                    Fov = 68f,
                    Current = true
                };
                AddChild(_chaseCamera);
            }

            if (_playerCamera != null)
            {
                _playerCamera.Current = false;
            }

            _chaseCamera.Current = true;
            UpdateChaseCamera();
            return;
        }

        if (_chaseCamera != null)
        {
            _chaseCamera.Current = false;
        }

        if (_playerCamera != null)
        {
            _playerCamera.Current = true;
        }
    }

    private void UpdateChaseCamera()
    {
        if (_chaseCamera == null)
        {
            return;
        }

        var camPos = _shipPos + new Vector3(_shipPos.X * 0.15f, 3.4f, 11.5f);
        _chaseCamera.GlobalPosition = camPos;
        _chaseCamera.LookAt(_shipPos + new Vector3(0f, 1.1f, -6f), Vector3.Up);
    }

    private void RecoverIfOffDeck()
    {
        if (_player == null || _phase is Phase.Waiting or Phase.Flight or Phase.Jumping)
        {
            return;
        }

        var pos = _player.GlobalPosition;
        var onDeck = pos.Y >= _shipPos.Y - 1.15f
            && Mathf.Abs(pos.X - _shipPos.X) <= 2.4f
            && pos.Z <= _shipPos.Z + 4.2f
            && pos.Z >= _shipPos.Z - 4.4f;
        if (onDeck)
        {
            return;
        }

        _player.PlaceAt(new Vector3(_shipPos.X, _shipPos.Y, _shipPos.Z + 0.3f));
        _companion?.SnapToTarget();
        GD.Print("The Unbinding: recovered the captain to The Lantern’s quiet deck.");
    }

    private void UpdateVerify(float dt)
    {
        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        if (_phase == Phase.Flight)
        {
            _mouseSteer = 0.15f;
            _verifyWait = 0.2f;
            return;
        }

        if (_phase is Phase.AfterJump or Phase.ChartChat)
        {
            _awaitingConfirmRelease = false;
            _confirmCooldown = 0f;
            AdvanceLine();
            _verifyWait = 0.35f;
            return;
        }

        if (_phase == Phase.Hub && _player != null)
        {
            if (_verifyFlavour == 0 && !_chartInspected && _chartRoom != null)
            {
                _player.PlaceAt(_chartRoom.GlobalPosition + new Vector3(0f, 0.1f, 0.8f));
                _companion?.SnapToTarget();
                OnChartRoomUsed(_chartRoom);
                _verifyWait = 0.35f;
                return;
            }

            if (_beacon != null)
            {
                _player.PlaceAt(_beacon.GlobalPosition + new Vector3(0f, 0.1f, 0.8f));
                _companion?.SnapToTarget();
                if (_verifyFlavour == 1)
                {
                    LockBeacon();
                }
                else if (!_beaconRead)
                {
                    OnBeaconUsed(_beacon);
                    _verifyWait = 0.35f;
                }
                else
                {
                    OnBeaconUsed(_beacon);
                }
            }
        }
    }

    private void FinishVerify()
    {
        var flew = true;
        foreach (var passed in _buoyPassed)
        {
            flew &= passed;
        }

        var ended = _beaconSeen && _phase == Phase.BeaconLocked && _gate is { Visible: false };
        var ready = flew && ended && _companion?.CompanionName == "Bramble";
        GD.Print(ready
            ? $"The Unbinding: Scene 5 verify finished after the flight, gate, and beacon. flavour={_verifyFlavour}."
            : "The Unbinding: Scene 5 verify finished with a missing beat.");
        GetTree().Quit(ready ? 0 : 1);
    }

    private bool WantsConfirm()
    {
        var held = Input.IsActionPressed("confirm") || Input.IsActionPressed("interact");
        if (_awaitingConfirmRelease)
        {
            if (!held)
            {
                _awaitingConfirmRelease = false;
            }

            return false;
        }

        if (_confirmCooldown > 0f)
        {
            return false;
        }

        return Input.IsActionJustPressed("confirm") || Input.IsActionJustPressed("interact");
    }

    private void ArmConfirmGate()
    {
        _confirmCooldown = ConfirmCooldownSeconds;
        _awaitingConfirmRelease = true;
    }
}
