using Godot;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 2 archive-lens puzzle. Match each lens to its waystone ring.
/// Optional escalating hints from Orin. No fail state.
/// </summary>
public partial class Chapter2PuzzleDirector : SceneDirector
{
    private enum Phase
    {
        Waiting,
        Puzzle,
        Unlocking,
        Complete
    }

    private Phase _phase = Phase.Waiting;
    private ArchiveLens[] _lenses = [];
    private StoryInteractable? _hintLectern;
    private StaticBody3D? _archiveGate;
    private OmniLight3D? _waystoneGlow;
    private MeshInstance3D? _waystoneMesh;
    private StandardMaterial3D? _waystoneMaterial;
    private int _hintLevel;
    private bool _unlockStarted;
    private bool _curiousExplorer;
    private bool _directPragmatic;
    private bool _verify;
    private bool _verifyHintDone;
    private bool _verifyWantsHint;
    private float _verifyWait;

    public int HintLevel => _hintLevel;
    public bool PuzzleSolved => _phase is Phase.Unlocking or Phase.Complete;

    protected override string LevelName => "SunkenLibraryLevel";

    public override void _Ready()
    {
        AddToGroup("chapter2_puzzle");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        FlushPendingFeedback();
        if (_verify && _phase is Phase.Puzzle or Phase.Unlocking)
        {
            UpdateVerify((float)delta);
        }
    }

    public void BeginFromOrin(bool curiousExplorer, bool directPragmatic)
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _curiousExplorer = curiousExplorer;
        _directPragmatic = directPragmatic;
        _phase = Phase.Puzzle;
        EnablePuzzle(true);
        Hud?.ShowFeedback(
            directPragmatic
                ? "Align the three archive lenses. The waystone will do the rest. Ask Orin if you want a hint."
                : "Match each archive lens to the glowing ring beside it. Ask Orin if you want a hint.",
            7.5f);

        GD.Print("The Unbinding: Chapter 2 puzzle ready. Three archive lenses wait in the gallery.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        BindCast();
        _lenses =
        [
            LevelNode<ArchiveLens>("ArchiveLensA")!,
            LevelNode<ArchiveLens>("ArchiveLensB")!,
            LevelNode<ArchiveLens>("ArchiveLensC")!
        ];
        _hintLectern = LevelNode<StoryInteractable>("OrinHintLectern");
        _archiveGate = LevelNode<StaticBody3D>("ArchiveGate");
        _waystoneGlow = LevelNode<OmniLight3D>("WaystoneGlow");
        var waystone = LevelNode<Node3D>("ArchiveWaystone");
        _waystoneMesh = waystone?.GetNodeOrNull<MeshInstance3D>("Mesh")
            ?? waystone?.FindChild("Mesh", recursive: true, owned: false) as MeshInstance3D;
        _waystoneMaterial = _waystoneMesh?.MaterialOverride as StandardMaterial3D;

        foreach (var lens in _lenses)
        {
            if (lens == null)
            {
                continue;
            }

            lens.LensAligned -= OnLensAligned;
            lens.LensAligned += OnLensAligned;
        }

        Rebind(_hintLectern, OnHintAsked);
        SetStoryEnabled(_hintLectern, false);

        _verify = ChapterLaunch.IsChapter2VerifyRequested(OS.GetEnvironment);
        _verifyWantsHint = ChapterLaunch.ParseChapter2Hint(OS.GetEnvironment(ChapterLaunch.Chapter2HintEnvVar)) == 1;
        if (_verify)
        {
            GD.Print($"The Unbinding: Chapter 2 puzzle verify mode on, hint={(_verifyWantsHint ? 1 : 0)}.");
        }
    }

    private void EnablePuzzle(bool enabled)
    {
        foreach (var lens in _lenses)
        {
            if (lens != null)
            {
                lens.StoryEnabled = enabled;
            }
        }

        SetStoryEnabled(_hintLectern, enabled);
    }

    private void OnHintAsked(StoryInteractable lectern)
    {
        lectern.Rearm();
        if (_phase != Phase.Puzzle)
        {
            QueueFeedback("The lenses are already aligned. The waystone is awake.", 6f);
            return;
        }

        _hintLevel++;
        if (_hintLevel == 1)
        {
            QueueFeedback(Chapter2StoryRules.HintLevel1, 9f);
            GD.Print("The Unbinding: Chapter 2 hint 1 — match lens symbols to the waystone rings.");
            return;
        }

        var next = FirstUnsolvedLens();
        if (next == null)
        {
            QueueFeedback("Every lens already matches its waystone ring.", 6f);
            return;
        }

        if (_hintLevel == 2)
        {
            QueueFeedback(
                Chapter2StoryRules.HintLevel2(
                    Chapter2StoryRules.LensTitle(next.Name.ToString()),
                    next.CurrentSymbolName,
                    next.TargetSymbolName,
                    next.RingName),
                9f);
            GD.Print($"The Unbinding: Chapter 2 hint 2 — {next.Name} needs {next.TargetSymbolName}.");
            return;
        }

        next.CycleOnce();
        QueueFeedback(
            Chapter2StoryRules.HintNudge(Chapter2StoryRules.LensTitle(next.Name.ToString()), next.CurrentSymbolName),
            8f);
        GD.Print($"The Unbinding: Chapter 2 hint {_hintLevel} — nudged {next.Name} to {next.CurrentSymbolName}.");
    }

    private void OnLensAligned(ArchiveLens _)
    {
        var aligned = CountAligned();
        QueueFeedback($"{aligned} of 3 archive lenses aligned.", 4.5f);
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
        EnablePuzzle(false);
        OpenArchiveGate();
        LightWaystone();
        Hud?.ShowFeedback(Chapter2StoryRules.UnlockFeedback(_directPragmatic), 8f);
        GD.Print("The Unbinding: last archive lens aligned. The waystone wakes.");
        GetTree().CreateTimer(1.4).Timeout += FinishUnlock;
    }

    private void FinishUnlock()
    {
        if (_phase != Phase.Unlocking)
        {
            return;
        }

        _phase = Phase.Complete;
        var join = FirstInGroup<Chapter2JoinDirector>("chapter2_join");
        join?.BeginAfterPuzzle(_curiousExplorer);
        GD.Print("The Unbinding: archive gallery gate is open. Orin can join the party.");
    }

    private void OpenArchiveGate()
    {
        if (_archiveGate == null)
        {
            return;
        }

        DisableBody(_archiveGate);
        var fade = CreateTween();
        fade.TweenProperty(_archiveGate, "position:y", _archiveGate.Position.Y - 3.4f, 0.8f);
        var label = LevelNode<Node3D>("ArchiveGateLabel");
        if (label != null)
        {
            label.Visible = false;
        }
    }

    private void LightWaystone()
    {
        if (_waystoneGlow != null)
        {
            var tween = CreateTween();
            tween.TweenProperty(_waystoneGlow, "light_energy", 3.8f, 0.7f);
        }

        if (_waystoneMaterial != null)
        {
            _waystoneMaterial.EmissionEnabled = true;
            _waystoneMaterial.Emission = new Color(0.45f, 0.82f, 1f);
            _waystoneMaterial.EmissionEnergyMultiplier = 2.8f;
        }
    }

    private void UpdateVerify(float dt)
    {
        if (Captain == null || _phase != Phase.Puzzle)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        if (_verifyWantsHint && !_verifyHintDone && _hintLectern != null)
        {
            var alignedBefore = CountAligned();
            OnHintAsked(_hintLectern);
            var alignedAfter = CountAligned();
            _verifyHintDone = alignedAfter == alignedBefore && _hintLevel == 1;
            GD.Print(_verifyHintDone
                ? "The Unbinding: first Chapter 2 hint stayed gentle and did not solve a lens."
                : "The Unbinding: first Chapter 2 hint changed a lens; expected a readable clue only.");
            OnHintAsked(_hintLectern);
            _verifyWait = 0.35f;
            return;
        }

        if (!_verifyWantsHint)
        {
            _verifyHintDone = true;
        }

        var next = FirstUnsolvedLens();
        if (next == null)
        {
            return;
        }

        Captain.PlaceAt(next.GlobalPosition + new Vector3(0f, 0.12f, 1.15f));
        Companion?.SnapToTarget();
        next.StoryEnabled = true;
        next.CycleOnce();
        _verifyWait = 0.42f;
    }

    private ArchiveLens? FirstUnsolvedLens()
    {
        foreach (var lens in _lenses)
        {
            if (lens != null && !lens.Aligned)
            {
                return lens;
            }
        }

        return null;
    }

    private int CountAligned()
    {
        var count = 0;
        foreach (var lens in _lenses)
        {
            if (lens?.Aligned == true)
            {
                count++;
            }
        }

        return count;
    }

    public bool VerifyHintSatisfied => !_verifyWantsHint || _verifyHintDone;
}
