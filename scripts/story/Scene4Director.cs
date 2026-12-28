using Godot;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 4: slot the compass key, wake Bramble, offer two voices, and
/// heroically repel two boarders. Scene 5 begins after the ship is ready to leave.
/// </summary>
public partial class Scene4Director : Chapter1Director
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

    private const float LiftHeight = 2.85f;
    private static readonly Color BoarderColor = new(0.34f, 0.26f, 0.22f);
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
    private bool _ringsSpinning;
    private float _ringTime;
    private float _lifted;
    private float _deckY = 2.55f;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice;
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
        TickConfirm(dt);
        SpinRings(dt);
        RecoverIfOffRaisedDeck();

        if (_phase == Phase.Waiting)
        {
            return;
        }

        if (_phase == Phase.Choice)
        {
            UpdateChoiceHighlight(ref _choiceHighlight, Chapter1StoryRules.Scene4ChoiceLabels.Length);
        }

        if (_phase is Phase.Greeting or Phase.Choice || (_phase == Phase.Flourish && _flourishReady))
        {
            if (WantsConfirm(choosing: _phase == Phase.Choice))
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

        if (TryReadChoiceKey(@event, 2, out var index))
        {
            Choose(index);
            GetViewport().SetInputAsHandled();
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

        Hud?.ShowFeedback("The Lantern’s helm waits. Slot the compass key into the astrolabe.", 7.5f);
        GD.Print("The Unbinding: Scene 4 begins on The Lantern’s deck. The helm is ready.");
        if (_verify)
        {
            _verifyWait = 0.45f;
        }
    }

    private void BindWorld()
    {
        BindCast();
        _helm = LevelNode<StoryInteractable>("HelmAstrolabe");
        _repel = LevelNode<StoryInteractable>("RearRailRepel");
        _starRings = LevelNode<Node3D>("StarRings");
        _alcove = LevelNode<Node3D>("BrambleAlcove");
        _alcoveDoor = _alcove?.GetNodeOrNull<StaticBody3D>("AlcoveDoor");
        _astrolabeGlow = LevelNode<OmniLight3D>("AstrolabeGlow");
        _skiff = GetTree().Root.FindChild("VaneSkiff", recursive: true, owned: false) as Node3D;

        Rebind(_helm, OnHelmUsed);
        Rebind(_repel, OnRepelUsed);
        SetStoryEnabled(_repel, false);
        BindChoices(Choose);

        _verify = VerifyOptions.IsSceneRequested(OS.GetEnvironment, 4)
            || VerifyOptions.ContinuesPast(OS.GetEnvironment, 4);
        _verifyChoice = VerifyOptions.ParseScene4Choice(OS.GetEnvironment("UNBINDING_VERIFY_SCENE4_CHOICE"));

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
            var piece = LevelNode<StoryInteractable>(name);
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

        Captain?.SetStoryLocked(true, carried: true);
        Hud?.ShowFeedback("The compass key seats. Star-rings spin up, and The Lantern lifts from the cradle.", 7f);
        GD.Print("The Unbinding: compass key slotted. Star-rings spinning. The Lantern lifts.");
        LiftShip();
    }

    private void HideHeldKey()
    {
        var held = Captain?.GetNodeOrNull<Node3D>("HeldCompassKey");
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

        if (Captain != null)
        {
            tween.TweenProperty(Captain, "global_position:y", Captain.GlobalPosition.Y + LiftHeight, 2.1f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);
        }

        if (Companion != null)
        {
            tween.TweenProperty(Companion, "global_position:y", Companion.GlobalPosition.Y + LiftHeight, 2.1f)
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
        if (Captain != null)
        {
            var landed = Captain.GlobalPosition;
            landed.Y = _deckY;
            Captain.PlaceAt(landed);
        }

        Companion?.SnapToTarget();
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

        _occupantsSnapshotted = Captain != null;
        if (Captain != null)
        {
            _playerLiftedPose = Captain.GlobalTransform;
        }

        if (Companion != null)
        {
            _companionLiftedPose = Companion.GlobalTransform;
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

        if (_occupantsSnapshotted && Captain != null)
        {
            Captain.GlobalTransform = _playerLiftedPose;
        }

        if (_occupantsSnapshotted && Companion != null)
        {
            Companion.GlobalTransform = _companionLiftedPose;
        }
    }

    private void OpenAlcoveAndWakeBramble()
    {
        if (_alcoveDoor != null)
        {
            DisableBody(_alcoveDoor);
            var doorTween = CreateTween();
            doorTween.TweenProperty(_alcoveDoor, "position:x", _alcoveDoor.Position.X + 0.85f, 0.7f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.Out);
        }

        Companion?.BecomeBramble();
        if (Companion != null && Captain != null)
        {
            Companion.GlobalPosition = new Vector3(0.85f, _deckY, -67.45f);
            Companion.SnapToTarget();
        }

        _phase = Phase.Greeting;
        _lineIndex = 0;
        _lines =
        [
            "An alcove opens. Bramble, a tall porcelain-and-brass construct, dusts off his lapel.",
            "Good evening, Captain. We appear to be one hundred and twelve years behind schedule, and there are uninvited gentlemen scraping the varnish."
        ];
        ShowCurrentLine();
        ArmConfirm();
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
        Hud?.ShowDialogueLine(speaker, _lines[_lineIndex], ContinueHint);
        Captain?.SetMouseCaptured(false);
        Captain?.SetStoryLocked(true);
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
        ArmConfirm();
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
        Hud?.ShowDialogueChoices(
            "Captain",
            Chapter1StoryRules.Scene4ChoicePrompt,
            Chapter1StoryRules.Scene4ChoiceLabels,
            _choiceHighlight);
        Captain?.SetMouseCaptured(false);
        Captain?.SetStoryLocked(true);
        ArmConfirm();
        GD.Print("The Unbinding: Scene 4 dialogue wheel ready. Both voices are offered.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        var choice = Chapter1StoryRules.ClampScene4Choice(index);
        Story.Scene4Choice = choice;
        _phase = Phase.Flourish;
        _flourishReady = false;
        _lineIndex = 0;
        Hud?.HideDialogue();
        PlayChoiceFlourish(choice);
        ArmConfirm();
        GD.Print(choice == Chapter1StoryRules.Scene4Choice.CuriousExplorer
            ? "The Unbinding: Scene 4 choice — Curious Explorer. Bramble plots a smooth arc."
            : "The Unbinding: Scene 4 choice — Dashing Swashbuckler. Barrel-roll out of the drydock.");
    }

    private void PlayChoiceFlourish(Chapter1StoryRules.Scene4Choice choice)
    {
        Captain?.SetStoryLocked(true, carried: true);
        _lines = Chapter1StoryRules.Scene4FlourishLines(choice);
        if (choice == Chapter1StoryRules.Scene4Choice.CuriousExplorer)
        {
            SmoothArc();
        }
        else
        {
            BarrelRoll();
        }
    }

    private void SmoothArc()
    {
        SnapshotLiftedPose();
        if (Companion != null)
        {
            Companion.FollowEnabled = false;
        }

        var tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(ApplySmoothArc), 0f, 1f, 1.6f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += FinishFlourish;
        Hud?.ShowFeedback("Bramble plots a smooth arc. The Lantern eases off the cradle.", 5f);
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
        ApplyOccupantTransform(Captain, _playerLiftedPose, center, yaw, 0f);
        ApplyOccupantTransform(Companion, _companionLiftedPose, center, yaw, 0f);
    }

    private void ApplyOccupantRoll(Vector3 center, float angle)
    {
        ApplyOccupantTransform(Captain, _playerLiftedPose, center, 0f, angle);
        ApplyOccupantTransform(Companion, _companionLiftedPose, center, 0f, angle);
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
        if (Companion != null)
        {
            Companion.FollowEnabled = false;
        }

        var tween = CreateTween();
        tween.TweenMethod(Callable.From<float>(ApplyBarrelRoll), 0f, 1f, 1.8f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += FinishFlourish;
        Hud?.ShowFeedback("A dramatic barrel-roll. The Lantern clears the drydock with a flourish.", 5f);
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
        if (Companion != null)
        {
            Companion.FollowEnabled = true;
        }

        if (Captain != null)
        {
            var landed = Captain.GlobalPosition;
            landed.Y = _deckY;
            Captain.PlaceAt(landed);
        }

        Companion?.SnapToTarget();
        _flourishReady = true;
        _lineIndex = 0;
        ShowCurrentLine();
        ArmConfirm();
    }

    private void BeginBoarders()
    {
        _phase = Phase.Boarders;
        Hud?.HideDialogue();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        SpawnBoarders();
        if (_repel != null)
        {
            _repel.StoryEnabled = true;
            _repel.Rearm();
        }

        Hud?.ShowFeedback("Two Syndicate boarders grapple the rear rail. One repel with Bramble’s pulse-shield will send them safely off.", 8f);
        GD.Print("The Unbinding: two Syndicate boarders at the rear rail.");
        if (_verify)
        {
            _verifyWait = 0.4f;
        }
    }

    private void SpawnBoarders()
    {
        _boarderA = SpawnFigure("BoarderA", "Syndicate Boarder", new Vector3(-0.7f, _deckY, -71.05f), BoarderColor, 1.55f, 0.28f);
        _boarderB = SpawnFigure("BoarderB", "Syndicate Boarder", new Vector3(0.7f, _deckY, -71.05f), BoarderColor, 1.55f, 0.28f);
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

        Captain?.SetStoryLocked(true);
        RaisePulseShield();
        FloatBoardersToSkiff();
        Hud?.ShowFeedback("Bramble’s pulse-shield blooms. The boarders float safely onto Vane’s skiff.", 7f);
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

        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        Hud?.ShowFeedback("The boarders are safely away. The Lantern is ready to leave.", 6f);
        GD.Print("The Unbinding: Scene 4 complete. The ship is ready to leave.");
        var scene5 = FirstInGroup<Scene5Director>("scene5");
        scene5?.BeginAfterRepel();
        if (_verify && !VerifyOptions.ContinuesPast(OS.GetEnvironment, 4))
        {
            var ready = Captain != null && Companion?.CompanionName == "Bramble" && Story.Scene4Choice != null;
            GD.Print(ready
                ? $"The Unbinding: Scene 4 verify finished after choice {Story.Scene4Choice} and the repel."
                : "The Unbinding: Scene 4 verify finished with a missing beat.");
            GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
        }
    }

    private void UpdateVerify(float dt)
    {
        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        if (_phase == Phase.Helm && Captain != null && _helm != null)
        {
            Captain.PlaceAt(new Vector3(0f, 2.55f, -66.55f));
            Companion?.SnapToTarget();
            _helm.StoryEnabled = true;
            SlotKeyAndLift();
            _verifyWait = 0.4f;
            return;
        }

        if (_phase == Phase.Greeting || (_phase == Phase.Flourish && _flourishReady))
        {
            ForceConfirmReady();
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

        if (_phase == Phase.Boarders && Captain != null)
        {
            Captain.PlaceAt(new Vector3(0f, _deckY, -70.35f));
            Companion?.SnapToTarget();
            RepelBoarders();
            _verifyWait = 0.4f;
        }
    }

    private void RecoverIfOffRaisedDeck()
    {
        if (!_deckRecoveryEnabled || Captain == null || _lifted <= 0f || _phase == Phase.Waiting || (_phase == Phase.Flourish && !_flourishReady))
        {
            return;
        }

        if (Captain.GlobalPosition.Y >= _deckY - 1.15f)
        {
            return;
        }

        Captain.PlaceAt(new Vector3(0f, _deckY, -67.4f));
        Companion?.SnapToTarget();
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
}
