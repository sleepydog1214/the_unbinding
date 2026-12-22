using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 4: slot the compass key, wake Bramble, offer two voices, and
/// heroically repel two boarders. Scene 5 begins after the ship is ready to leave.
/// </summary>
public partial class Scene4Director : Node3D
{
    private enum Phase
    {
        Waiting,
        Helm,
        Awakening,
        Greeting,
        Choice,
        Flourish,
        Boarders,
        Repelling,
        Complete
    }

    private const float ConfirmCooldownSeconds = 0.4f;
    private const float LiftHeight = 2.85f;
    private static readonly Vector3 ShipCenter = new(0f, 2.55f, -67.7f);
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

    private Phase _phase = Phase.Waiting;
    private PlayerController? _player;
    private HudController? _hud;
    private CompanionFollower? _companion;
    private StoryInteractable? _helm;
    private StoryInteractable? _repel;
    private Node3D? _starRings;
    private Node3D? _alcove;
    private StaticBody3D? _alcoveDoor;
    private OmniLight3D? _astrolabeGlow;
    private Node3D? _skiff;
    private Node3D? _boarderA;
    private Node3D? _boarderB;
    private MeshInstance3D? _pulseShield;
    private readonly System.Collections.Generic.List<Node3D> _shipParts = [];
    private readonly System.Collections.Generic.Dictionary<Node3D, Transform3D> _liftedPose = [];
    private Transform3D _playerLiftedPose;
    private Transform3D _companionLiftedPose;
    private bool _occupantsSnapshotted;
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private int _scene4Choice = -1;
    private float _confirmCooldown;
    private bool _awaitingConfirmRelease;
    private bool _navHeld;
    private bool _ringsSpinning;
    private float _ringTime;
    private float _lifted;
    private float _deckY = 2.55f;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice;
    private bool _hudBound;
    private bool _flourishReady;
    private bool _deckRecoveryEnabled = true;

    public void SetDeckRecoveryEnabled(bool enabled)
    {
        _deckRecoveryEnabled = enabled;
    }

    public override void _Ready()
    {
        AddToGroup("scene4");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmCooldown = Mathf.Max(0f, _confirmCooldown - dt);
        SpinRings(dt);
        RecoverIfOffRaisedDeck();

        if (_phase == Phase.Waiting)
        {
            return;
        }

        if (_phase == Phase.Choice)
        {
            UpdateChoiceNavigation();
        }

        if (_phase is Phase.Greeting or Phase.Choice || (_phase == Phase.Flourish && _flourishReady))
        {
            if (WantsConfirm())
            {
                HandleConfirm();
            }
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
            if (key.PhysicalKeycode is Key.Key1 or Key.Kp1)
            {
                Choose(0);
                GetViewport().SetInputAsHandled();
            }
            else if (key.PhysicalKeycode is Key.Key2 or Key.Kp2)
            {
                Choose(1);
                GetViewport().SetInputAsHandled();
            }
        }
    }

    public void BeginFromDeck()
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        CollectShipParts();
        _phase = Phase.Helm;
        DisableEarlierDeckPrompts();
        if (_helm != null)
        {
            _helm.StoryEnabled = true;
            _helm.Rearm();
        }

        _hud?.ShowFeedback("The Lantern’s helm waits. Slot the compass key into the astrolabe.", 7.5f);
        GD.Print("The Unbinding: Scene 4 begins on The Lantern’s deck. The helm is ready.");
        if (_verify)
        {
            _verifyWait = 0.45f;
        }
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _companion = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _helm = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/HelmAstrolabe");
        _repel = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/RearRailRepel");
        _starRings = GetNodeOrNull<Node3D>("../GreyboxLevel/StarRings");
        _alcove = GetNodeOrNull<Node3D>("../GreyboxLevel/BrambleAlcove");
        _alcoveDoor = _alcove?.GetNodeOrNull<StaticBody3D>("AlcoveDoor");
        _astrolabeGlow = GetNodeOrNull<OmniLight3D>("../GreyboxLevel/AstrolabeGlow");
        _skiff = GetTree().Root.FindChild("VaneSkiff", recursive: true, owned: false) as Node3D;

        if (_helm != null)
        {
            _helm.Activated -= OnHelmUsed;
            _helm.Activated += OnHelmUsed;
        }

        if (_repel != null)
        {
            _repel.Activated -= OnRepelUsed;
            _repel.Activated += OnRepelUsed;
            _repel.StoryEnabled = false;
        }

        if (_hud != null && !_hudBound)
        {
            _hud.DialogueChoicePressed += Choose;
            _hudBound = true;
        }

        _verify = OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") == "1";
        if (int.TryParse(OS.GetEnvironment("UNBINDING_VERIFY_SCENE4_CHOICE"), out var verifyChoice))
        {
            _verifyChoice = Mathf.Clamp(verifyChoice, 0, 1);
        }

        if (_verify)
        {
            GD.Print($"The Unbinding: Scene 4 verify mode on, choice={_verifyChoice}.");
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
    }

    private void DisableEarlierDeckPrompts()
    {
        foreach (var name in new[] { "HintPlaque", "DockmasterLog", "GangplankBoard" })
        {
            var piece = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/" + name);
            if (piece != null)
            {
                piece.StoryEnabled = false;
            }
        }
    }

    private void OnHelmUsed(StoryInteractable _)
    {
        if (_phase != Phase.Helm)
        {
            _helm?.Rearm();
            return;
        }

        SlotKeyAndLift();
    }

    private void SlotKeyAndLift()
    {
        if (_phase != Phase.Helm)
        {
            return;
        }

        _phase = Phase.Awakening;
        if (_helm != null)
        {
            _helm.StoryEnabled = false;
        }

        HideHeldKey();
        _ringsSpinning = true;
        if (_astrolabeGlow != null)
        {
            var glow = CreateTween();
            glow.TweenProperty(_astrolabeGlow, "light_energy", 3.6f, 0.8f);
        }

        _player?.SetStoryLocked(true);
        _hud?.ShowFeedback("The compass key seats. Star-rings spin up, and The Lantern lifts from the cradle.", 7f);
        GD.Print("The Unbinding: compass key slotted. Star-rings spinning. The Lantern lifts.");
        LiftShip();
    }

    private void HideHeldKey()
    {
        var held = _player?.GetNodeOrNull<Node3D>("HeldCompassKey");
        if (held != null)
        {
            held.Visible = false;
        }
    }

    private void LiftShip()
    {
        var tween = CreateTween();
        tween.SetParallel(true);
        foreach (var part in _shipParts)
        {
            tween.TweenProperty(part, "position:y", part.Position.Y + LiftHeight, 2.1f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);
        }

        if (_player != null)
        {
            tween.TweenProperty(_player, "global_position:y", _player.GlobalPosition.Y + LiftHeight, 2.1f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);
        }

        if (_companion != null)
        {
            tween.TweenProperty(_companion, "global_position:y", _companion.GlobalPosition.Y + LiftHeight, 2.1f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);
        }

        tween.Finished += FinishLift;
    }

    private void FinishLift()
    {
        if (_phase != Phase.Awakening)
        {
            return;
        }

        _lifted = LiftHeight;
        _deckY = 2.55f + LiftHeight;
        if (_player != null)
        {
            var landed = _player.GlobalPosition;
            landed.Y = _deckY;
            _player.PlaceAt(landed);
        }

        _companion?.SnapToTarget();
        SnapshotLiftedPose();
        OpenAlcoveAndWakeBramble();
    }

    private void SnapshotLiftedPose()
    {
        _liftedPose.Clear();
        foreach (var part in _shipParts)
        {
            _liftedPose[part] = part.Transform;
        }

        _occupantsSnapshotted = _player != null;
        if (_player != null)
        {
            _playerLiftedPose = _player.GlobalTransform;
        }

        if (_companion != null)
        {
            _companionLiftedPose = _companion.GlobalTransform;
        }
    }

    private void RestoreLiftedPose()
    {
        foreach (var pair in _liftedPose)
        {
            if (GodotObject.IsInstanceValid(pair.Key))
            {
                pair.Key.Transform = pair.Value;
            }
        }

        if (_occupantsSnapshotted && _player != null)
        {
            _player.GlobalTransform = _playerLiftedPose;
        }

        if (_occupantsSnapshotted && _companion != null)
        {
            _companion.GlobalTransform = _companionLiftedPose;
        }
    }

    private void OpenAlcoveAndWakeBramble()
    {
        if (_alcoveDoor != null)
        {
            _alcoveDoor.CollisionLayer = 0;
            _alcoveDoor.CollisionMask = 0;
            foreach (var child in _alcoveDoor.GetChildren())
            {
                if (child is CollisionShape3D shape)
                {
                    shape.Disabled = true;
                }
            }

            var doorTween = CreateTween();
            doorTween.TweenProperty(_alcoveDoor, "position:x", _alcoveDoor.Position.X + 0.85f, 0.7f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.Out);
        }

        _companion?.BecomeBramble();
        if (_companion != null && _player != null)
        {
            _companion.GlobalPosition = new Vector3(0.85f, _deckY, -67.45f);
            _companion.SnapToTarget();
        }

        _phase = Phase.Greeting;
        _lineIndex = 0;
        _lines =
        [
            "An alcove opens. Bramble, a tall porcelain-and-brass construct, dusts off his lapel.",
            "Good evening, Captain. We appear to be one hundred and twelve years behind schedule, and there are uninvited gentlemen scraping the varnish."
        ];
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print("The Unbinding: Bramble awakens from the alcove and greets the captain.");
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Greeting && _lineIndex == 1
            ? "Bramble"
            : _phase == Phase.Flourish
                ? "The Lantern"
                : "Bramble";
        _hud?.ShowDialogueLine(speaker, _lines[_lineIndex], "Space  /  Click  /  A     Continue");
        _player?.SetMouseCaptured(false);
        _player?.SetStoryLocked(true);
    }

    private void HandleConfirm()
    {
        if (_phase == Phase.Choice)
        {
            Choose(_choiceHighlight);
            return;
        }

        AdvanceLine();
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

        if (_phase == Phase.Greeting)
        {
            ShowChoiceWheel();
            return;
        }

        if (_phase == Phase.Flourish)
        {
            BeginBoarders();
        }
    }

    private void ShowChoiceWheel()
    {
        _phase = Phase.Choice;
        _choiceHighlight = 0;
        _hud?.ShowDialogueChoices(
            "Captain",
            "Bramble waits for a heading. Both voices keep the escape moving.",
            [
                "Curious Explorer  —  “Glad you’re awake, Bramble—take navigation while I hold the helm.”",
                "Dashing Swashbuckler  —  “Don’t worry about the varnish—let’s see what this ship can really do.”"
            ],
            _choiceHighlight);
        _player?.SetMouseCaptured(false);
        _player?.SetStoryLocked(true);
        ArmConfirmGate();
        GD.Print("The Unbinding: Scene 4 dialogue wheel ready. Both voices are offered.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        index = Mathf.Clamp(index, 0, 1);
        _scene4Choice = index;
        _phase = Phase.Flourish;
        _flourishReady = false;
        _lineIndex = 0;
        _hud?.HideDialogue();
        PlayChoiceFlourish(index);
        ArmConfirmGate();
        GD.Print(index == 0
            ? "The Unbinding: Scene 4 choice — Curious Explorer. Bramble plots a smooth arc."
            : "The Unbinding: Scene 4 choice — Dashing Swashbuckler. Barrel-roll out of the drydock.");
    }

    private void PlayChoiceFlourish(int index)
    {
        _player?.SetStoryLocked(true);
        if (index == 0)
        {
            _lines =
            [
                "“Glad you’re awake, Bramble—take navigation while I hold the helm.”",
                "Bramble takes navigation and plots a smooth arc toward open sky."
            ];
            SmoothArc();
        }
        else
        {
            _lines =
            [
                "“Don’t worry about the varnish—let’s see what this ship can really do.”",
                "Dry brace. The Lantern barrel-rolls out of the drydock, varnish intact."
            ];
            BarrelRoll();
        }
    }

    private void SmoothArc()
    {
        SnapshotLiftedPose();
        if (_companion != null)
        {
            _companion.FollowEnabled = false;
        }

        var tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(ApplySmoothArc), 0f, 1f, 1.6f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += FinishFlourish;
        _hud?.ShowFeedback("Bramble plots a smooth arc. The Lantern eases off the cradle.", 5f);
    }

    private void ApplySmoothArc(float t)
    {
        var yaw = Mathf.DegToRad(16f * Mathf.Sin(t * Mathf.Pi));
        var center = ShipCenter + new Vector3(0f, _lifted, 0f);
        foreach (var pair in _liftedPose)
        {
            if (!GodotObject.IsInstanceValid(pair.Key))
            {
                continue;
            }

            var rest = pair.Value;
            var offset = rest.Origin - center;
            var turned = new Vector3(
                offset.X * Mathf.Cos(yaw) + offset.Z * Mathf.Sin(yaw),
                offset.Y,
                -offset.X * Mathf.Sin(yaw) + offset.Z * Mathf.Cos(yaw));
            pair.Key.Position = center + turned;
            pair.Key.Rotation = rest.Basis.GetEuler() + new Vector3(0f, yaw, 0f);
        }

        ApplyOccupantYaw(center, yaw);
    }

    private void ApplyOccupantYaw(Vector3 center, float yaw)
    {
        ApplyOccupantTransform(_player, _playerLiftedPose, center, yaw, 0f);
        ApplyOccupantTransform(_companion, _companionLiftedPose, center, yaw, 0f);
    }

    private void ApplyOccupantRoll(Vector3 center, float angle)
    {
        ApplyOccupantTransform(_player, _playerLiftedPose, center, 0f, angle);
        ApplyOccupantTransform(_companion, _companionLiftedPose, center, 0f, angle);
    }

    private static void ApplyOccupantTransform(Node3D? occupant, Transform3D rest, Vector3 center, float yaw, float roll)
    {
        if (occupant == null)
        {
            return;
        }

        var offset = rest.Origin - center;
        Vector3 moved;
        if (Mathf.Abs(roll) > 0.0001f)
        {
            moved = new Vector3(
                offset.X * Mathf.Cos(roll) - offset.Y * Mathf.Sin(roll),
                offset.X * Mathf.Sin(roll) + offset.Y * Mathf.Cos(roll),
                offset.Z);
            occupant.GlobalPosition = center + moved;
            occupant.Rotation = rest.Basis.GetEuler() + new Vector3(0f, 0f, roll);
            return;
        }

        moved = new Vector3(
            offset.X * Mathf.Cos(yaw) + offset.Z * Mathf.Sin(yaw),
            offset.Y,
            -offset.X * Mathf.Sin(yaw) + offset.Z * Mathf.Cos(yaw));
        occupant.GlobalPosition = center + moved;
        occupant.Rotation = rest.Basis.GetEuler() + new Vector3(0f, yaw, 0f);
    }

    private void BarrelRoll()
    {
        SnapshotLiftedPose();
        if (_companion != null)
        {
            _companion.FollowEnabled = false;
        }

        var tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(ApplyBarrelRoll), 0f, 1f, 1.8f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += FinishFlourish;
        _hud?.ShowFeedback("A dramatic barrel-roll. The Lantern clears the drydock with a flourish.", 5f);
    }

    private void ApplyBarrelRoll(float t)
    {
        var angle = t * Mathf.Tau;
        var center = ShipCenter + new Vector3(0f, _lifted, 0f);
        foreach (var pair in _liftedPose)
        {
            if (!GodotObject.IsInstanceValid(pair.Key))
            {
                continue;
            }

            var rest = pair.Value;
            var offset = rest.Origin - center;
            var rolled = new Vector3(
                offset.X * Mathf.Cos(angle) - offset.Y * Mathf.Sin(angle),
                offset.X * Mathf.Sin(angle) + offset.Y * Mathf.Cos(angle),
                offset.Z);
            pair.Key.Position = center + rolled;
            pair.Key.Rotation = rest.Basis.GetEuler() + new Vector3(0f, 0f, angle);
        }

        ApplyOccupantRoll(center, angle);
    }

    private void FinishFlourish()
    {
        RestoreLiftedPose();
        if (_companion != null)
        {
            _companion.FollowEnabled = true;
        }

        if (_player != null)
        {
            var landed = _player.GlobalPosition;
            landed.Y = _deckY;
            _player.PlaceAt(landed);
        }

        _companion?.SnapToTarget();
        _flourishReady = true;
        _lineIndex = 0;
        ShowCurrentLine();
        ArmConfirmGate();
    }

    private void BeginBoarders()
    {
        _phase = Phase.Boarders;
        _hud?.HideDialogue();
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        SpawnBoarders();
        if (_repel != null)
        {
            _repel.StoryEnabled = true;
            _repel.Rearm();
        }

        _hud?.ShowFeedback("Two Syndicate boarders grapple the rear rail. One repel with Bramble’s pulse-shield will send them safely off.", 8f);
        GD.Print("The Unbinding: two Syndicate boarders at the rear rail.");
        if (_verify)
        {
            _verifyWait = 0.4f;
        }
    }

    private void SpawnBoarders()
    {
        _boarderA = SpawnBoarder("BoarderA", "Syndicate Boarder", new Vector3(-0.7f, _deckY, -71.05f));
        _boarderB = SpawnBoarder("BoarderB", "Syndicate Boarder", new Vector3(0.7f, _deckY, -71.05f));
    }

    private Node3D SpawnBoarder(string name, string label, Vector3 position)
    {
        var figure = new Node3D { Name = name, Position = position };
        var material = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.34f, 0.26f, 0.22f),
            Roughness = 0.55f,
            Metallic = 0.12f
        };
        figure.AddChild(new MeshInstance3D
        {
            Name = "Body",
            Mesh = new CapsuleMesh { Radius = 0.28f, Height = 1.55f },
            MaterialOverride = material,
            Position = new Vector3(0f, 0.78f, 0f)
        });
        figure.AddChild(new MeshInstance3D
        {
            Name = "Head",
            Mesh = new SphereMesh { Radius = 0.18f, Height = 0.36f },
            MaterialOverride = material,
            Position = new Vector3(0f, 1.62f, 0f)
        });
        figure.AddChild(new Label3D
        {
            Name = "NameLabel",
            Text = label,
            Position = new Vector3(0f, 2.05f, 0f),
            FontSize = 22,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(figure);
        return figure;
    }

    private void OnRepelUsed(StoryInteractable _)
    {
        if (_phase != Phase.Boarders)
        {
            _repel?.Rearm();
            return;
        }

        RepelBoarders();
    }

    private void RepelBoarders()
    {
        if (_phase != Phase.Boarders)
        {
            return;
        }

        _phase = Phase.Repelling;
        if (_repel != null)
        {
            _repel.StoryEnabled = false;
        }

        _player?.SetStoryLocked(true);
        RaisePulseShield();
        FloatBoardersToSkiff();
        _hud?.ShowFeedback("Bramble’s pulse-shield blooms. The boarders float safely onto Vane’s skiff.", 7f);
        GD.Print("The Unbinding: heroic repel. Boarders float onto Vane’s skiff. No fail wall.");
        GetTree().CreateTimer(2.3).Timeout += CompleteScene;
    }

    private void RaisePulseShield()
    {
        _pulseShield = new MeshInstance3D
        {
            Name = "PulseShield",
            Mesh = new SphereMesh { Radius = 1.35f, Height = 2.7f },
            Position = new Vector3(0f, _deckY + 1.1f, -70.4f),
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(0.45f, 0.82f, 1f, 0.28f),
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                EmissionEnabled = true,
                Emission = new Color(0.4f, 0.78f, 1f),
                EmissionEnergyMultiplier = 2.2f
            }
        };
        AddChild(_pulseShield);
        var tween = CreateTween();
        tween.TweenProperty(_pulseShield, "scale", new Vector3(1.35f, 1.15f, 1.35f), 0.55f);
    }

    private void FloatBoardersToSkiff()
    {
        _skiff ??= GetTree().Root.FindChild("VaneSkiff", recursive: true, owned: false) as Node3D;
        var skiffPos = _skiff?.GlobalPosition ?? new Vector3(7.4f, 0.45f, -61.2f);
        FloatBoarder(_boarderA, skiffPos + new Vector3(-0.45f, 0.85f, 0.2f));
        FloatBoarder(_boarderB, skiffPos + new Vector3(0.45f, 0.85f, -0.15f));
    }

    private void FloatBoarder(Node3D? boarder, Vector3 destination)
    {
        if (boarder == null)
        {
            return;
        }

        var tween = CreateTween();
        tween.TweenProperty(boarder, "global_position", destination, 1.8f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Parallel().TweenProperty(boarder, "rotation_degrees:z", boarder.Position.X < 0f ? 18f : -18f, 1.8f);
    }

    private void CompleteScene()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        if (_pulseShield != null)
        {
            _pulseShield.Visible = false;
        }

        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        _hud?.ShowFeedback("The boarders are safely away. The Lantern is ready to leave.", 6f);
        GD.Print("The Unbinding: Scene 4 complete. The ship is ready to leave.");
        var scene5 = GetTree().GetFirstNodeInGroup("scene5") as Scene5Director;
        scene5?.BeginAfterRepel();
        if (_verify && OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") != "1")
        {
            var ready = _player != null && _companion?.CompanionName == "Bramble" && _scene4Choice >= 0;
            GD.Print(ready
                ? $"The Unbinding: Scene 4 verify finished after choice {_scene4Choice} and the repel."
                : "The Unbinding: Scene 4 verify finished with a missing beat.");
            GetTree().Quit(ready ? 0 : 1);
        }
    }

    private void UpdateVerify(float dt)
    {
        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        if (_phase == Phase.Helm && _player != null && _helm != null)
        {
            _player.PlaceAt(new Vector3(0f, 2.55f, -66.55f));
            _companion?.SnapToTarget();
            _helm.StoryEnabled = true;
            SlotKeyAndLift();
            _verifyWait = 0.4f;
            return;
        }

        if (_phase == Phase.Greeting || (_phase == Phase.Flourish && _flourishReady))
        {
            _awaitingConfirmRelease = false;
            _confirmCooldown = 0f;
            HandleConfirm();
            _verifyWait = 0.45f;
            return;
        }

        if (_phase == Phase.Choice)
        {
            Choose(_verifyChoice);
            _verifyWait = 0.45f;
            return;
        }

        if (_phase == Phase.Boarders && _player != null)
        {
            _player.PlaceAt(new Vector3(0f, _deckY, -70.35f));
            _companion?.SnapToTarget();
            RepelBoarders();
            _verifyWait = 0.4f;
        }
    }

    private void RecoverIfOffRaisedDeck()
    {
        if (!_deckRecoveryEnabled || _player == null || _lifted <= 0f || _phase == Phase.Waiting || (_phase == Phase.Flourish && !_flourishReady))
        {
            return;
        }

        if (_player.GlobalPosition.Y >= _deckY - 1.15f)
        {
            return;
        }

        _player.PlaceAt(new Vector3(0f, _deckY, -67.4f));
        _companion?.SnapToTarget();
        GD.Print("The Unbinding: recovered the captain to The Lantern’s raised deck.");
    }

    private void SpinRings(float dt)
    {
        if (!_ringsSpinning || _starRings == null)
        {
            return;
        }

        _ringTime += dt;
        var ringA = _starRings.GetNodeOrNull<Node3D>("RingA");
        var ringB = _starRings.GetNodeOrNull<Node3D>("RingB");
        var ringC = _starRings.GetNodeOrNull<Node3D>("RingC");
        ringA?.RotateY(dt * 1.8f);
        ringB?.RotateX(dt * 1.35f);
        ringC?.RotateZ(dt * 1.55f);
    }

    private void UpdateChoiceNavigation()
    {
        var axis = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var look = Input.GetVector("look_left", "look_right", "look_up", "look_down");
        var vertical = axis.Y;
        if (Mathf.Abs(look.Y) > Mathf.Abs(vertical))
        {
            vertical = look.Y;
        }

        if (Mathf.Abs(vertical) < 0.55f)
        {
            _navHeld = false;
            return;
        }

        if (_navHeld)
        {
            return;
        }

        _navHeld = true;
        _choiceHighlight = (_choiceHighlight + 1) % 2;
        _hud?.SetDialogueChoiceHighlight(_choiceHighlight);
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

        var confirmPressed = Input.IsActionJustPressed("confirm") || Input.IsActionJustPressed("interact");
        if (!confirmPressed)
        {
            return false;
        }

        if (_phase == Phase.Choice && MouseConfirmOnly())
        {
            return false;
        }

        return true;
    }

    private static bool MouseConfirmOnly()
    {
        if (!Input.IsMouseButtonPressed(MouseButton.Left))
        {
            return false;
        }

        return !Input.IsPhysicalKeyPressed(Key.Space)
            && !Input.IsPhysicalKeyPressed(Key.Enter)
            && !Input.IsPhysicalKeyPressed(Key.E)
            && !AnyJoyConfirmPressed();
    }

    private static bool AnyJoyConfirmPressed()
    {
        foreach (var device in Input.GetConnectedJoypads())
        {
            if (Input.IsJoyButtonPressed(device, JoyButton.A) || Input.IsJoyButtonPressed(device, JoyButton.X))
            {
                return true;
            }
        }

        return false;
    }

    private void ArmConfirmGate()
    {
        _confirmCooldown = ConfirmCooldownSeconds;
        _awaitingConfirmRelease = true;
    }
}
