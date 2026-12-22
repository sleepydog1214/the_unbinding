using System;
using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 3: first sight of The Lantern, three mooring locks, optional hint
/// and flavour, then boarding. Scene 4 begins on the deck.
/// </summary>
public partial class Scene3Director : Node3D
{
    private enum Phase
    {
        Waiting,
        Reveal,
        Puzzle,
        Unlocking,
        Boarding,
        Complete
    }

    private const float RevealSeconds = 4.4f;
    private const float ConfirmCooldownSeconds = 0.4f;

    private Phase _phase = Phase.Waiting;
    private PlayerController? _player;
    private HudController? _hud;
    private Camera3D? _playerCamera;
    private Camera3D? _revealCamera;
    private CompanionFollower? _companion;
    private Scene1Director? _scene1;
    private MooringLock[] _locks = [];
    private StoryInteractable? _hintPlaque;
    private StoryInteractable? _logbook;
    private StoryInteractable? _gangplankBoard;
    private Node3D? _gangplank;
    private StaticBody3D? _gangplankBarrier;
    private Node3D? _heldKey;
    private string? _pendingFeedback;
    private float _pendingFeedbackSeconds = 4f;
    private Node3D? _compassKey;
    private MeshInstance3D? _hull;
    private StandardMaterial3D? _hullMaterial;
    private StandardMaterial3D? _compassMaterial;
    private readonly OmniLight3D?[] _deckLights = new OmniLight3D?[4];
    private readonly MeshInstance3D?[] _deckLanterns = new MeshInstance3D?[4];
    private Node3D? _skiff;
    private float _revealElapsed;
    private float _humTime;
    private float _confirmCooldown;
    private bool _awaitingConfirmRelease;
    private int _hintLevel;
    private bool _logRead;
    private bool _unlockStarted;
    private bool _boardingMove;
    private bool _verify;
    private bool _verifyHintDone;
    private float _verifyWait;
    private string _route = "trolley";

    public override void _Ready()
    {
        AddToGroup("scene3");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmCooldown = Mathf.Max(0f, _confirmCooldown - dt);
        PulseKeyAndHull(dt);
        FlushPendingFeedback();

        if (_phase == Phase.Waiting)
        {
            return;
        }

        if (_phase == Phase.Reveal)
        {
            UpdateReveal(dt);
            if (WantsConfirm())
            {
                FinishReveal();
            }
        }

        if (_verify && _phase is Phase.Puzzle or Phase.Unlocking or Phase.Boarding)
        {
            UpdateVerify(dt);
        }

        if (_phase == Phase.Boarding && !_boardingMove)
        {
            TryFinishBoarding();
        }
    }

    public void BeginFromBerth(string route)
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _route = string.IsNullOrEmpty(route) ? "trolley" : route;
        _phase = Phase.Reveal;
        DisableScene2SetPieces();
        _player?.SetCatwalkCamera(false);
        EnablePuzzleInteractables(false);
        AttachHeldKey();
        StartRevealCamera();
        if (_verify)
        {
            _revealElapsed = RevealSeconds;
        }
        _hud?.ShowOpeningBeat(
            "Berth Nine. The Lantern sleeps in the forgotten drydock.",
            "Space  /  Click  /  A     Skip");
        ArmConfirmGate();
        GD.Print($"The Unbinding: Scene 3 begins from the {_route} route. First sight of The Lantern.");
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _companion = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _scene1 = GetTree().GetFirstNodeInGroup("scene1") as Scene1Director;
        _playerCamera = _player?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");
        _locks =
        [
            GetNodeOrNull<MooringLock>("../GreyboxLevel/MooringLockA")!,
            GetNodeOrNull<MooringLock>("../GreyboxLevel/MooringLockB")!,
            GetNodeOrNull<MooringLock>("../GreyboxLevel/MooringLockC")!
        ];
        _hintPlaque = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/HintPlaque");
        _logbook = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/DockmasterLog");
        _gangplankBoard = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/GangplankBoard");
        _gangplank = GetNodeOrNull<Node3D>("../GreyboxLevel/Gangplank");
        _gangplankBarrier = GetNodeOrNull<StaticBody3D>("../GreyboxLevel/GangplankBarrier");
        _compassKey = GetNodeOrNull<Node3D>("../GreyboxLevel/CompassKey");
        _hull = GetNodeOrNull<MeshInstance3D>("../GreyboxLevel/LanternHull/Mesh")
            ?? FindHullMesh();
        _hullMaterial = _hull?.MaterialOverride as StandardMaterial3D;
        _compassMaterial = _compassKey?.GetNodeOrNull<MeshInstance3D>("Mesh")?.MaterialOverride as StandardMaterial3D;

        for (var i = 0; i < _deckLights.Length; i++)
        {
            _deckLights[i] = GetNodeOrNull<OmniLight3D>($"../GreyboxLevel/DeckLantern{i + 1}Light");
            _deckLanterns[i] = GetNodeOrNull<MeshInstance3D>($"../GreyboxLevel/DeckLantern{i + 1}");
            if (_deckLights[i] != null)
            {
                _deckLights[i]!.LightEnergy = 0f;
            }

            if (_deckLanterns[i]?.MaterialOverride is StandardMaterial3D deckMaterial)
            {
                deckMaterial.EmissionEnabled = true;
                deckMaterial.EmissionEnergyMultiplier = 0f;
            }
        }

        foreach (var mooring in _locks)
        {
            if (mooring == null)
            {
                continue;
            }

            mooring.LockAligned -= OnLockAligned;
            mooring.LockAligned += OnLockAligned;
        }

        BindRepeatable(_hintPlaque, OnHintAsked);
        BindRepeatable(_logbook, OnLogbookRead);
        if (_gangplankBoard != null)
        {
            _gangplankBoard.Activated -= OnGangplankBoard;
            _gangplankBoard.Activated += OnGangplankBoard;
            _gangplankBoard.StoryEnabled = false;
        }

        _verify = OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") == "1";
        if (_verify)
        {
            GD.Print("The Unbinding: Scene 3 verify mode on.");
        }
    }

    private MeshInstance3D? FindHullMesh()
    {
        var hull = GetNodeOrNull<Node3D>("../GreyboxLevel/LanternHull");
        return hull?.GetNodeOrNull<MeshInstance3D>("Mesh")
            ?? hull?.FindChild("Mesh", recursive: true, owned: false) as MeshInstance3D;
    }

    private void BindRepeatable(StoryInteractable? interactable, Action<StoryInteractable> handler)
    {
        if (interactable == null)
        {
            return;
        }

        interactable.Activated -= handler;
        interactable.Activated += handler;
        interactable.StoryEnabled = false;
    }

    private void DisableScene2SetPieces()
    {
        foreach (var name in new[] { "ZipTrolley", "DrawbridgeWinch", "CranePulley" })
        {
            var piece = GetNodeOrNull<StoryInteractable>("../GreyboxLevel/" + name);
            if (piece != null)
            {
                piece.StoryEnabled = false;
            }
        }
    }

    private void StartRevealCamera()
    {
        _revealCamera = new Camera3D
        {
            Name = "BerthRevealCamera",
            Fov = 64f,
            Current = true
        };
        AddChild(_revealCamera);
        _revealCamera.GlobalPosition = new Vector3(0.2f, 0.85f, -60.6f);
        _revealCamera.LookAt(new Vector3(0f, 1.6f, -67.4f), Vector3.Up);
        if (_playerCamera != null)
        {
            _playerCamera.Current = false;
        }

        _player?.SetStoryLocked(true);
    }

    private void UpdateReveal(float dt)
    {
        if (_revealCamera == null)
        {
            FinishReveal();
            return;
        }

        _revealElapsed += dt;
        var t = Mathf.Clamp(_revealElapsed / RevealSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        var fromPos = new Vector3(0.2f, 0.85f, -60.6f);
        var toPos = new Vector3(-1.4f, 5.2f, -59.4f);
        _revealCamera.GlobalPosition = fromPos.Lerp(toPos, t);
        var lookFrom = new Vector3(0f, 1.4f, -67.2f);
        var lookTo = new Vector3(0f, 4.6f, -68.4f);
        _revealCamera.LookAt(lookFrom.Lerp(lookTo, t), Vector3.Up);

        if (_revealElapsed >= RevealSeconds)
        {
            FinishReveal();
        }
    }

    private void FinishReveal()
    {
        if (_phase != Phase.Reveal)
        {
            return;
        }

        if (_revealCamera != null)
        {
            _revealCamera.Current = false;
            _revealCamera.QueueFree();
            _revealCamera = null;
        }

        if (_playerCamera != null)
        {
            _playerCamera.Current = true;
        }

        _hud?.HideOpeningBeat();
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        _phase = Phase.Puzzle;
        EnablePuzzleInteractables(true);
        _hud?.ShowFeedback("The compass key pulses with the hull. Match each lock to its hull ring.", 7.5f);
        ArmConfirmGate();
        GD.Print("The Unbinding: Scene 3 puzzle ready. Three mooring locks wait at the dock edge.");
        if (_verify)
        {
            _verifyWait = 0.35f;
        }
    }

    private void EnablePuzzleInteractables(bool enabled)
    {
        foreach (var mooring in _locks)
        {
            if (mooring != null)
            {
                mooring.StoryEnabled = enabled;
            }
        }

        SetStoryInteractable(_hintPlaque, enabled);
        SetStoryInteractable(_logbook, enabled);
    }

    private static void SetStoryInteractable(StoryInteractable? interactable, bool enabled)
    {
        if (interactable == null)
        {
            return;
        }

        interactable.StoryEnabled = enabled;
        if (enabled)
        {
            interactable.Rearm();
        }
    }

    private void OnHintAsked(StoryInteractable plaque)
    {
        plaque.Rearm();
        if (_phase != Phase.Puzzle)
        {
            QueueFeedback("The locks are already open. The gangplank is ready.", 6f);
            return;
        }

        _hintLevel++;
        if (_hintLevel == 1)
        {
            QueueFeedback(
                "Hint: each bronze winch must show the same symbol as the glowing ring on the hull beside it. Press E or X once to turn a lock one step.",
                9f);
            GD.Print("The Unbinding: Scene 3 hint 1 — match lock symbols to the hull rings.");
            return;
        }

        var next = FirstUnsolvedLock();
        if (next == null)
        {
            QueueFeedback("Every lock already matches its hull ring.", 6f);
            return;
        }

        if (_hintLevel == 2)
        {
            QueueFeedback(
                $"Hint: {LockTitle(next)} still shows {next.CurrentSymbolName}. Turn it until it shows {next.TargetSymbolName}, the same as {next.HullRingName}.",
                9f);
            GD.Print($"The Unbinding: Scene 3 hint 2 — {next.Name} needs {next.TargetSymbolName}.");
            return;
        }

        next.CycleOnce();
        QueueFeedback(
            $"A gentle turn: {LockTitle(next)} now shows {next.CurrentSymbolName}. Ask again if you want another step.",
            8f);
        GD.Print($"The Unbinding: Scene 3 hint {_hintLevel} — nudged {next.Name} to {next.CurrentSymbolName}.");
    }

    private void OnLogbookRead(StoryInteractable log)
    {
        log.Rearm();
        _logRead = true;
        var explorer = _scene1?.ChoseCuriousExplorer == true;
        if (explorer)
        {
            _hud?.ShowJournalNote("Codex: The sloop is The Lantern. The dockmaster’s log hints at a dormant crewman below.");
            QueueFeedback(
                "Dockmaster’s log: She has been asleep for a hundred years. The ship’s name is The Lantern, and a crewman still sleeps below.",
                9f);
            GD.Print("The Unbinding: Curious Explorer read the dockmaster’s log. The Lantern and a dormant crewman are noted.");
            return;
        }

        QueueFeedback(
            "Dockmaster’s log: the sleeping sloop is named The Lantern. A later hand mentions a crewman below decks.",
            8f);
        GD.Print("The Unbinding: dockmaster’s log inspected. Progress stays open.");
    }

    private void OnLockAligned(MooringLock _)
    {
        var aligned = CountAligned();
        QueueFeedback($"{aligned} of 3 mooring locks aligned.", 4.5f);
        if (aligned >= 3)
        {
            BeginUnlock();
        }
    }

    private void BeginUnlock()
    {
        if (_unlockStarted)
        {
            return;
        }

        _unlockStarted = true;
        _phase = Phase.Unlocking;
        EnablePuzzleInteractables(false);
        SetStoryInteractable(_logbook, true);
        LowerGangplank();
        LightDeckLanterns();
        var pragmatic = _scene1?.ChoseDirectPragmatic == true;
        _hud?.ShowFeedback(
            pragmatic
                ? "The last lock releases. Amber lanterns light. Board promptly — Vane’s skiff is closing in."
                : "The last lock releases. Amber deck-lanterns ignite, and the gangplank settles.",
            8f);
        GD.Print("The Unbinding: last mooring lock released. Deck lanterns lighting.");
        GetTree().CreateTimer(1.6).Timeout += FinishUnlock;
    }

    private void FinishUnlock()
    {
        if (_phase != Phase.Unlocking)
        {
            return;
        }

        _phase = Phase.Boarding;
        if (_gangplankBoard != null)
        {
            _gangplankBoard.StoryEnabled = true;
            _gangplankBoard.Rearm();
        }

        GD.Print("The Unbinding: gangplank is usable. The captain can board The Lantern.");
        if (_verify)
        {
            _verifyWait = 0.25f;
        }
    }

    private void LowerGangplank()
    {
        if (_gangplankBarrier != null)
        {
            _gangplankBarrier.CollisionLayer = 0;
            _gangplankBarrier.CollisionMask = 0;
            foreach (var child in _gangplankBarrier.GetChildren())
            {
                if (child is CollisionShape3D shape)
                {
                    shape.Disabled = true;
                }
            }

            var fade = CreateTween();
            fade.TweenProperty(_gangplankBarrier, "position:y", _gangplankBarrier.Position.Y - 1.6f, 0.7f);
        }

        EnableBoardingRamp();
        GD.Print("The Unbinding: gangplank ramp ready for The Lantern.");
    }

    private void EnableBoardingRamp()
    {
        var ramp = GetNodeOrNull<StaticBody3D>("../GreyboxLevel/GangplankRamp");
        if (ramp == null)
        {
            return;
        }

        ramp.CollisionLayer = 1;
        ramp.CollisionMask = 1;
        foreach (var child in ramp.GetChildren())
        {
            if (child is CollisionShape3D shape)
            {
                shape.Disabled = false;
            }

            if (child is MeshInstance3D mesh)
            {
                mesh.Visible = true;
            }
        }
    }

    private void LightDeckLanterns()
    {
        for (var i = 0; i < _deckLights.Length; i++)
        {
            var light = _deckLights[i];
            var mesh = _deckLanterns[i];
            var delay = 0.28f * i;
            GetTree().CreateTimer(delay).Timeout += () =>
            {
                if (light != null)
                {
                    var tween = CreateTween();
                    tween.TweenProperty(light, "light_energy", 2.8f, 0.45f);
                }

                if (mesh?.MaterialOverride is StandardMaterial3D material)
                {
                    material.EmissionEnabled = true;
                    material.Emission = new Color(1f, 0.72f, 0.28f);
                    material.EmissionEnergyMultiplier = 2.8f;
                }
            };
        }
    }

    private void OnGangplankBoard(StoryInteractable _)
    {
        if (_phase != Phase.Boarding || _player == null || _boardingMove)
        {
            _gangplankBoard?.Rearm();
            return;
        }

        BoardPromptly();
    }

    private void BoardPromptly()
    {
        if (_player == null || _boardingMove || _phase == Phase.Complete)
        {
            return;
        }

        _boardingMove = true;
        _player.SetStoryLocked(true);
        var deck = new Vector3(0f, 2.55f, -66.6f);
        var tween = CreateTween();
        tween.TweenProperty(_player, "global_position", deck, 0.85f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += () =>
        {
            _player?.PlaceAt(deck);
            _companion?.SnapToTarget();
            _player?.SetStoryLocked(false);
            CompleteBoarding();
        };
        GD.Print("The Unbinding: boarding promptly across the gangplank.");
    }

    private void TryFinishBoarding()
    {
        if (_player == null)
        {
            return;
        }

        var position = _player.GlobalPosition;
        var onDeck = position.Y >= 2.15f && position.Z <= -64.6f && position.Z >= -71.4f && Mathf.Abs(position.X) <= 2.3f;
        if (onDeck)
        {
            CompleteBoarding();
        }
    }

    private void CompleteBoarding()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        ApproachVaneSkiff();
        var explorerNote = _logRead && _scene1?.ChoseCuriousExplorer == true
            ? " The log’s dormant crewman can wait below."
            : string.Empty;
        _hud?.ShowFeedback(
            "The captain stands on The Lantern’s deck. Vane’s skiff approaches. The helm is ahead." + explorerNote,
            8f);
        GD.Print("The Unbinding: Scene 3 complete. The captain boarded The Lantern.");
        var scene4 = GetTree().GetFirstNodeInGroup("scene4") as Scene4Director;
        scene4?.BeginFromDeck();
        if (_verify
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") != "1"
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") != "1")
        {
            var boarded = _player != null && _player.GlobalPosition.Y >= 2.1f;
            var hinted = _verifyHintDone && _hintLevel >= 1;
            GD.Print(boarded && hinted
                ? "The Unbinding: Scene 3 verify boarded after testing the hint."
                : "The Unbinding: Scene 3 verify finished with a missing board or hint.");
            GetTree().Quit(boarded && hinted ? 0 : 1);
        }
    }

    private void ApproachVaneSkiff()
    {
        _skiff = new Node3D
        {
            Name = "VaneSkiff",
            Position = new Vector3(11.5f, 0.35f, -58.5f)
        };
        var hull = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.42f, 0.18f, 0.16f),
            Metallic = 0.2f,
            Roughness = 0.45f
        };
        _skiff.AddChild(new MeshInstance3D
        {
            Name = "Hull",
            Mesh = new BoxMesh { Size = new Vector3(1.6f, 0.45f, 3.4f) },
            MaterialOverride = hull
        });
        _skiff.AddChild(new Label3D
        {
            Text = "Vane’s skiff",
            Position = new Vector3(0f, 1.1f, 0f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.82f, 0.7f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.08f, 0.08f)
        });
        AddChild(_skiff);
        var tween = CreateTween();
        tween.TweenProperty(_skiff, "position", new Vector3(7.4f, 0.45f, -61.2f), 2.4f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.Out);
        GD.Print("The Unbinding: Vane’s skiff approaches Berth Nine.");
    }

    private void UpdateVerify(float dt)
    {
        if (_player == null)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            ReleaseMove();
            return;
        }

        if (_phase == Phase.Puzzle)
        {
            if (!_verifyHintDone && _hintPlaque != null)
            {
                var alignedBefore = CountAligned();
                OnHintAsked(_hintPlaque);
                var alignedAfter = CountAligned();
                _verifyHintDone = alignedAfter == alignedBefore && _hintLevel == 1;
                GD.Print(_verifyHintDone
                    ? "The Unbinding: first hint stayed gentle and did not solve a lock."
                    : "The Unbinding: first hint changed a lock; expected a readable clue only.");
                OnHintAsked(_hintPlaque);
                _verifyWait = 0.4f;
                return;
            }

            if (_scene1?.ChoseCuriousExplorer == true && !_logRead && _logbook != null)
            {
                OnLogbookRead(_logbook);
                _verifyWait = 0.3f;
                return;
            }

            var next = FirstUnsolvedLock();
            if (next == null)
            {
                return;
            }

            _player.PlaceAt(next.GlobalPosition + new Vector3(0f, 0.12f, 1.15f));
            next.StoryEnabled = true;
            next.CycleOnce();
            _verifyWait = 0.42f;
            return;
        }

        if (_phase == Phase.Boarding)
        {
            if (_gangplankBoard != null)
            {
                _gangplankBoard.StoryEnabled = true;
            }

            if (_scene1?.ChoseDirectPragmatic == true)
            {
                if (!_boardingMove)
                {
                    BoardPromptly();
                }

                return;
            }

            _player.PlaceAt(new Vector3(0f, 2.55f, -66.6f));
            _companion?.SnapToTarget();
            TryFinishBoarding();
        }
    }

    private void QueueFeedback(string text, float seconds)
    {
        _pendingFeedback = text;
        _pendingFeedbackSeconds = seconds;
    }

    private void FlushPendingFeedback()
    {
        if (string.IsNullOrEmpty(_pendingFeedback))
        {
            return;
        }

        _hud?.ShowFeedback(_pendingFeedback, _pendingFeedbackSeconds);
        _pendingFeedback = null;
    }

    private void AttachHeldKey()
    {
        if (_player == null || _heldKey != null)
        {
            return;
        }

        _heldKey = new Node3D
        {
            Name = "HeldCompassKey",
            Position = new Vector3(0.28f, 1.15f, -0.22f)
        };
        var glow = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.86f, 0.68f, 0.28f),
            Metallic = 0.7f,
            Roughness = 0.28f,
            EmissionEnabled = true,
            Emission = new Color(1f, 0.82f, 0.35f),
            EmissionEnergyMultiplier = 1.8f
        };
        _heldKey.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = new Vector3(0.12f, 0.06f, 0.28f) },
            MaterialOverride = glow
        });
        _player.AddChild(_heldKey);
        _compassMaterial = glow;
    }

    private void PulseKeyAndHull(float dt)
    {
        if (_phase == Phase.Waiting)
        {
            return;
        }

        _humTime += dt;
        var pulse = 1.5f + Mathf.Sin(_humTime * 3.6f) * 0.85f;
        if (_compassMaterial != null)
        {
            _compassMaterial.EmissionEnabled = true;
            _compassMaterial.Emission = new Color(1f, 0.82f, 0.35f);
            _compassMaterial.EmissionEnergyMultiplier = pulse + 0.4f;
        }

        if (_hullMaterial != null)
        {
            _hullMaterial.EmissionEnabled = true;
            _hullMaterial.Emission = new Color(0.95f, 0.74f, 0.32f);
            _hullMaterial.EmissionEnergyMultiplier = 0.35f + pulse * 0.28f;
        }
    }

    private MooringLock? FirstUnsolvedLock()
    {
        foreach (var mooring in _locks)
        {
            if (mooring != null && !mooring.Aligned)
            {
                return mooring;
            }
        }

        return null;
    }

    private int CountAligned()
    {
        var count = 0;
        foreach (var mooring in _locks)
        {
            if (mooring?.Aligned == true)
            {
                count++;
            }
        }

        return count;
    }

    private static string LockTitle(MooringLock mooring)
    {
        return mooring.Name.ToString() switch
        {
            "MooringLockA" => "The port winch",
            "MooringLockB" => "The starboard winch",
            _ => "The stern winch"
        };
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

    private static void ReleaseMove()
    {
        Input.ActionRelease("move_forward");
        Input.ActionRelease("move_back");
        Input.ActionRelease("move_left");
        Input.ActionRelease("move_right");
    }
}
