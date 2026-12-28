using Godot;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 3: first sight of The Lantern, three mooring locks, optional hint
/// and flavour, then boarding. Scene 4 begins on the deck.
/// </summary>
public partial class Scene3Director : Chapter1Director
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

    private Phase _phase = Phase.Waiting;
    private MooringLock[] _locks = [];
    private StoryInteractable? _hintPlaque;
    private StoryInteractable? _logbook;
    private StoryInteractable? _gangplankBoard;
    private Node3D? _gangplank;
    private StaticBody3D? _gangplankBarrier;
    private Node3D? _heldKey;
    private Node3D? _compassKey;
    private MeshInstance3D? _hull;
    private StandardMaterial3D? _hullMaterial;
    private StandardMaterial3D? _compassMaterial;
    private readonly OmniLight3D?[] _deckLights = new OmniLight3D?[4];
    private readonly MeshInstance3D?[] _deckLanterns = new MeshInstance3D?[4];
    private Node3D? _skiff;
    private float _revealElapsed;
    private float _humTime;
    private int _hintLevel;
    private bool _unlockStarted;
    private bool _boardingMove;
    private bool _verify;
    private bool _verifyHintDone;
    private float _verifyWait;

    public override void _Ready()
    {
        AddToGroup("scene3");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);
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

    public void BeginFromBerth()
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _phase = Phase.Reveal;
        DisableScene2SetPieces();
        Captain?.SetCatwalkCamera(false);
        EnablePuzzleInteractables(false);
        AttachHeldKey();
        StartRevealCamera();
        if (_verify)
        {
            _revealElapsed = RevealSeconds;
        }
        Hud?.ShowOpeningBeat(
            "Berth Nine. The Lantern sleeps in the forgotten drydock.",
            SkipHint);
        ArmConfirm();
        GD.Print($"The Unbinding: Scene 3 begins from the {Story.BerthRoute} route. First sight of The Lantern.");
    }

    private void BindWorld()
    {
        BindCast();
        _locks =
        [
            LevelNode<MooringLock>("MooringLockA")!,
            LevelNode<MooringLock>("MooringLockB")!,
            LevelNode<MooringLock>("MooringLockC")!
        ];
        _hintPlaque = LevelNode<StoryInteractable>("HintPlaque");
        _logbook = LevelNode<StoryInteractable>("DockmasterLog");
        _gangplankBoard = LevelNode<StoryInteractable>("GangplankBoard");
        _gangplank = LevelNode<Node3D>("Gangplank");
        _gangplankBarrier = LevelNode<StaticBody3D>("GangplankBarrier");
        _compassKey = LevelNode<Node3D>("CompassKey");
        _hull = LevelNode<MeshInstance3D>("LanternHull/Mesh")
            ?? FindHullMesh();
        _hullMaterial = _hull?.MaterialOverride as StandardMaterial3D;
        _compassMaterial = _compassKey?.GetNodeOrNull<MeshInstance3D>("Mesh")?.MaterialOverride as StandardMaterial3D;

        for (var i = 0; i < _deckLights.Length; i++)
        {
            _deckLights[i] = LevelNode<OmniLight3D>($"DeckLantern{i + 1}Light");
            _deckLanterns[i] = LevelNode<MeshInstance3D>($"DeckLantern{i + 1}");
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

        Rebind(_hintPlaque, OnHintAsked);
        Rebind(_logbook, OnLogbookRead);
        Rebind(_gangplankBoard, OnGangplankBoard);
        SetStoryEnabled(_hintPlaque, false);
        SetStoryEnabled(_logbook, false);
        SetStoryEnabled(_gangplankBoard, false);

        _verify = VerifyOptions.IsSceneRequested(OS.GetEnvironment, 3)
            || VerifyOptions.ContinuesPast(OS.GetEnvironment, 3);
        if (_verify)
        {
            GD.Print("The Unbinding: Scene 3 verify mode on.");
        }
    }

    private MeshInstance3D? FindHullMesh()
    {
        var hull = LevelNode<Node3D>("LanternHull");
        return hull?.GetNodeOrNull<MeshInstance3D>("Mesh")
            ?? hull?.FindChild("Mesh", recursive: true, owned: false) as MeshInstance3D;
    }

    private void DisableScene2SetPieces()
    {
        foreach (var name in new[] { "ZipTrolley", "DrawbridgeWinch", "CranePulley" })
        {
            var piece = LevelNode<StoryInteractable>(name);
            if (piece != null)
            {
                piece.StoryEnabled = false;
            }
        }
    }

    private void StartRevealCamera()
    {
        StartCutsceneCamera("BerthRevealCamera", 64f, new Vector3(0.2f, 0.85f, -60.6f), new Vector3(0f, 1.6f, -67.4f));
        Captain?.SetStoryLocked(true);
    }

    private void UpdateReveal(float dt)
    {
        if (CutsceneCamera == null)
        {
            FinishReveal();
            return;
        }

        _revealElapsed += dt;
        var t = Mathf.Clamp(_revealElapsed / RevealSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        var fromPos = new Vector3(0.2f, 0.85f, -60.6f);
        var toPos = new Vector3(-1.4f, 5.2f, -59.4f);
        CutsceneCamera.GlobalPosition = fromPos.Lerp(toPos, t);
        var lookFrom = new Vector3(0f, 1.4f, -67.2f);
        var lookTo = new Vector3(0f, 4.6f, -68.4f);
        CutsceneCamera.LookAt(lookFrom.Lerp(lookTo, t), Vector3.Up);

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

        EndCutsceneCamera();

        Hud?.HideOpeningBeat();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        _phase = Phase.Puzzle;
        EnablePuzzleInteractables(true);
        Hud?.ShowFeedback("The compass key pulses with the hull. Match each lock to its hull ring.", 7.5f);
        ArmConfirm();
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

        SetStoryEnabled(_hintPlaque, enabled);
        SetStoryEnabled(_logbook, enabled);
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
            QueueFeedback(Chapter1StoryRules.HintLevel1, 9f);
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
                Chapter1StoryRules.HintLevel2(LockTitle(next), next.CurrentSymbolName, next.TargetSymbolName, next.HullRingName),
                9f);
            GD.Print($"The Unbinding: Scene 3 hint 2 — {next.Name} needs {next.TargetSymbolName}.");
            return;
        }

        next.CycleOnce();
        QueueFeedback(
            Chapter1StoryRules.HintNudge(LockTitle(next), next.CurrentSymbolName),
            8f);
        GD.Print($"The Unbinding: Scene 3 hint {_hintLevel} — nudged {next.Name} to {next.CurrentSymbolName}.");
    }

    private void OnLogbookRead(StoryInteractable log)
    {
        log.Rearm();
        Story.LogbookRead = true;
        var explorer = Story.IsCuriousExplorer;
        var journal = Chapter1StoryRules.LogbookJournal(explorer);
        if (journal != null)
        {
            Hud?.ShowJournalNote(journal);
            QueueFeedback(Chapter1StoryRules.LogbookFeedback(true), 9f);
            GD.Print("The Unbinding: Curious Explorer read the dockmaster’s log. The Lantern and a dormant crewman are noted.");
            return;
        }

        QueueFeedback(Chapter1StoryRules.LogbookFeedback(false), 8f);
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
        SetStoryEnabled(_logbook, true);
        LowerGangplank();
        LightDeckLanterns();
        var pragmatic = Story.IsDirectPragmatic;
        Hud?.ShowFeedback(Chapter1StoryRules.UnlockFeedback(pragmatic), 8f);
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
            DisableBody(_gangplankBarrier);
            var fade = CreateTween();
            fade.TweenProperty(_gangplankBarrier, "position:y", _gangplankBarrier.Position.Y - 1.6f, 0.7f);
        }

        EnableBoardingRamp();
        GD.Print("The Unbinding: gangplank ramp ready for The Lantern.");
    }

    private void EnableBoardingRamp()
    {
        var ramp = LevelNode<StaticBody3D>("GangplankRamp");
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
        if (_phase != Phase.Boarding || Captain == null || _boardingMove)
        {
            _gangplankBoard?.Rearm();
            return;
        }

        BoardPromptly();
    }

    private void BoardPromptly()
    {
        if (Captain == null || _boardingMove || _phase == Phase.Complete)
        {
            return;
        }

        _boardingMove = true;
        Captain.SetStoryLocked(true, carried: true);
        var deck = new Vector3(0f, 2.55f, -66.6f);
        var tween = CreateTween();
        tween.TweenProperty(Captain, "global_position", deck, 0.85f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.Finished += () =>
        {
            Captain?.PlaceAt(deck);
            Companion?.SnapToTarget();
            Captain?.SetStoryLocked(false);
            CompleteBoarding();
        };
        GD.Print("The Unbinding: boarding promptly across the gangplank.");
    }

    private void TryFinishBoarding()
    {
        if (Captain == null)
        {
            return;
        }

        var position = Captain.GlobalPosition;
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
        Hud?.ShowFeedback(
            Chapter1StoryRules.BoardingCompleteFeedback(Story.LogbookRead, Story.IsCuriousExplorer),
            8f);
        GD.Print("The Unbinding: Scene 3 complete. The captain boarded The Lantern.");
        var scene4 = FirstInGroup<Scene4Director>("scene4");
        scene4?.BeginFromDeck();
        if (_verify && !VerifyOptions.ContinuesPast(OS.GetEnvironment, 3))
        {
            var boarded = Captain != null && Captain.GlobalPosition.Y >= 2.1f;
            var hinted = _verifyHintDone && _hintLevel >= 1;
            GD.Print(boarded && hinted
                ? "The Unbinding: Scene 3 verify boarded after testing the hint."
                : "The Unbinding: Scene 3 verify finished with a missing board or hint.");
            GetTree().Quit(boarded && hinted ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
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
        if (Captain == null)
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

            if (Story.IsCuriousExplorer && !Story.LogbookRead && _logbook != null)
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

            Captain.PlaceAt(next.GlobalPosition + new Vector3(0f, 0.12f, 1.15f));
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

            if (Chapter1StoryRules.BoardsPromptly(Story.IsDirectPragmatic))
            {
                if (!_boardingMove)
                {
                    BoardPromptly();
                }

                return;
            }

            Captain.PlaceAt(new Vector3(0f, 2.55f, -66.6f));
            Companion?.SnapToTarget();
            TryFinishBoarding();
        }
    }

    private void AttachHeldKey()
    {
        if (Captain == null || _heldKey != null)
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
        Captain.AddChild(_heldKey);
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
        return Chapter1StoryRules.LockTitle(mooring.Name.ToString());
    }
}
