using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 bazaar encounter: Vesper drives the ruffians off with one press,
/// then three broker shutters match their stall rings. Optional escalating hints
/// from Orin. No fail state.
/// </summary>
public partial class Chapter3EncounterDirector : Node3D
{
    private enum Phase
    {
        Waiting,
        Ruffians,
        Puzzle,
        Unlocking,
        Complete
    }

    private Phase _phase = Phase.Waiting;
    private PlayerController? _player;
    private HudController? _hud;
    private CompanionFollower? _bramble;
    private CompanionFollower? _orin;
    private BazaarShutter[] _shutters = [];
    private StoryInteractable? _flourish;
    private StoryInteractable? _hintLectern;
    private StaticBody3D? _vaultGate;
    private OmniLight3D? _archGlow;
    private MeshInstance3D? _archMesh;
    private StandardMaterial3D? _archMaterial;
    private Node3D? _ruffianA;
    private Node3D? _ruffianB;
    private Node3D? _ruffianC;
    private string? _pendingFeedback;
    private float _pendingFeedbackSeconds = 4f;
    private int _hintLevel;
    private bool _ruffiansDrivenOff;
    private bool _unlockStarted;
    private bool _curiousExplorer;
    private bool _directPragmatic;
    private bool _dashingSwashbuckler;
    private bool _verify;
    private bool _verifyHintDone;
    private bool _verifyWantsHint;
    private float _verifyWait;

    public int HintLevel => _hintLevel;
    public bool RuffiansDrivenOff => _ruffiansDrivenOff;
    public bool PuzzleSolved => _phase is Phase.Unlocking or Phase.Complete;

    public override void _Ready()
    {
        AddToGroup("chapter3_encounter");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        FlushPendingFeedback();
        if (_verify && _phase is Phase.Ruffians or Phase.Puzzle or Phase.Unlocking)
        {
            UpdateVerify((float)delta);
        }
    }

    public void BeginFromVesper(bool curiousExplorer, bool directPragmatic, bool dashingSwashbuckler)
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _curiousExplorer = curiousExplorer;
        _directPragmatic = directPragmatic;
        _dashingSwashbuckler = dashingSwashbuckler;
        _phase = Phase.Ruffians;
        if (_flourish != null)
        {
            _flourish.StoryEnabled = true;
            _flourish.Rearm();
        }

        _hud?.ShowFeedback(
            directPragmatic
                ? "Ruffians hold the vault lane. Call Vesper’s flourish, then match the three shutters. Ask Orin if you want a hint."
                : "Bazaar ruffians block the broker vault. Call Vesper’s flourish with one press, then match each shutter to its stall ring.",
            7.5f);

        GD.Print("The Unbinding: Chapter 3 encounter ready. Ruffians hold the vault lane.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _bramble = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _orin = GetTree().GetFirstNodeInGroup("companion_orin") as CompanionFollower;
        _shutters =
        [
            GetNodeOrNull<BazaarShutter>("../TwilightBazaarLevel/BazaarShutterA")!,
            GetNodeOrNull<BazaarShutter>("../TwilightBazaarLevel/BazaarShutterB")!,
            GetNodeOrNull<BazaarShutter>("../TwilightBazaarLevel/BazaarShutterC")!
        ];
        _flourish = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/VesperFlourish");
        _hintLectern = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/OrinHintLectern");
        _vaultGate = GetNodeOrNull<StaticBody3D>("../TwilightBazaarLevel/VaultGate");
        _archGlow = GetNodeOrNull<OmniLight3D>("../TwilightBazaarLevel/ArchGlow");
        var arch = GetNodeOrNull<Node3D>("../TwilightBazaarLevel/SignalArch");
        _archMesh = arch?.GetNodeOrNull<MeshInstance3D>("Mesh")
            ?? arch?.FindChild("Mesh", recursive: true, owned: false) as MeshInstance3D;
        _archMaterial = _archMesh?.MaterialOverride as StandardMaterial3D;
        _ruffianA = GetNodeOrNull<Node3D>("../TwilightBazaarLevel/RuffianA");
        _ruffianB = GetNodeOrNull<Node3D>("../TwilightBazaarLevel/RuffianB");
        _ruffianC = GetNodeOrNull<Node3D>("../TwilightBazaarLevel/RuffianC");

        foreach (var shutter in _shutters)
        {
            if (shutter == null)
            {
                continue;
            }

            shutter.ShutterAligned -= OnShutterAligned;
            shutter.ShutterAligned += OnShutterAligned;
        }

        if (_flourish != null)
        {
            _flourish.Activated -= OnFlourishUsed;
            _flourish.Activated += OnFlourishUsed;
            _flourish.StoryEnabled = false;
        }

        if (_hintLectern != null)
        {
            _hintLectern.Activated -= OnHintAsked;
            _hintLectern.Activated += OnHintAsked;
            _hintLectern.StoryEnabled = false;
        }

        _verify = ChapterLaunch.IsChapter3VerifyRequested(OS.GetEnvironment);
        _verifyWantsHint = ChapterLaunch.ParseChapter3Hint(OS.GetEnvironment(ChapterLaunch.Chapter3HintEnvVar)) == 1;
        if (_verify)
        {
            GD.Print($"The Unbinding: Chapter 3 encounter verify mode on, hint={(_verifyWantsHint ? 1 : 0)}.");
        }
    }

    private void OnFlourishUsed(StoryInteractable flourish)
    {
        if (_phase != Phase.Ruffians)
        {
            flourish.Rearm();
            return;
        }

        DriveRuffiansOff();
    }

    private void DriveRuffiansOff()
    {
        if (_ruffiansDrivenOff)
        {
            return;
        }

        _ruffiansDrivenOff = true;
        if (_flourish != null)
        {
            _flourish.StoryEnabled = false;
        }

        FlingRuffian(_ruffianA, new Vector3(-4.8f, 0.2f, -42.4f));
        FlingRuffian(_ruffianB, new Vector3(0f, 0.15f, -39.2f));
        FlingRuffian(_ruffianC, new Vector3(4.8f, 0.2f, -42.4f));
        OpenVaultGate();
        _phase = Phase.Puzzle;
        EnablePuzzle(true);
        QueueFeedback(Chapter3StoryRules.RuffianFlourishFeedback(_dashingSwashbuckler), 8f);
        GD.Print("The Unbinding: Vesper’s flourish drove the bazaar ruffians off the vault lane.");
        if (_verify)
        {
            _verifyWait = 0.35f;
        }
    }

    private void FlingRuffian(Node3D? ruffian, Vector3 destination)
    {
        if (ruffian == null)
        {
            return;
        }

        if (ruffian is CollisionObject3D body)
        {
            body.CollisionLayer = 0;
            body.CollisionMask = 0;
        }

        foreach (var child in ruffian.GetChildren())
        {
            if (child is CollisionShape3D shape)
            {
                shape.Disabled = true;
            }
        }

        var tween = CreateTween();
        tween.TweenProperty(ruffian, "global_position", destination, 0.55f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.Out);
        tween.Parallel().TweenProperty(ruffian, "rotation_degrees:z", 78f, 0.55f);
    }

    private void EnablePuzzle(bool enabled)
    {
        foreach (var shutter in _shutters)
        {
            if (shutter != null)
            {
                shutter.StoryEnabled = enabled;
            }
        }

        if (_hintLectern != null)
        {
            _hintLectern.StoryEnabled = enabled;
            if (enabled)
            {
                _hintLectern.Rearm();
            }
        }
    }

    private void OnHintAsked(StoryInteractable lectern)
    {
        lectern.Rearm();
        if (_phase != Phase.Puzzle)
        {
            QueueFeedback("The shutters are already aligned. The signal arch is awake.", 6f);
            return;
        }

        _hintLevel++;
        if (_hintLevel == 1)
        {
            QueueFeedback(Chapter3StoryRules.HintLevel1, 9f);
            GD.Print("The Unbinding: Chapter 3 hint 1 — match shutter lanterns to the stall rings.");
            return;
        }

        var next = FirstUnsolvedShutter();
        if (next == null)
        {
            QueueFeedback("Every shutter already matches its stall ring.", 6f);
            return;
        }

        if (_hintLevel == 2)
        {
            QueueFeedback(
                Chapter3StoryRules.HintLevel2(
                    Chapter3StoryRules.ShutterTitle(next.Name.ToString()),
                    next.CurrentSymbolName,
                    next.TargetSymbolName,
                    next.RingName),
                9f);
            GD.Print($"The Unbinding: Chapter 3 hint 2 — {next.Name} needs {next.TargetSymbolName}.");
            return;
        }

        next.CycleOnce();
        QueueFeedback(
            Chapter3StoryRules.HintNudge(Chapter3StoryRules.ShutterTitle(next.Name.ToString()), next.CurrentSymbolName),
            8f);
        GD.Print($"The Unbinding: Chapter 3 hint {_hintLevel} — nudged {next.Name} to {next.CurrentSymbolName}.");
    }

    private void OnShutterAligned(BazaarShutter _)
    {
        var aligned = CountAligned();
        QueueFeedback($"{aligned} of 3 broker shutters aligned.", 4.5f);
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
        LightArch();
        _hud?.ShowFeedback(Chapter3StoryRules.UnlockFeedback(_directPragmatic), 8f);
        GD.Print("The Unbinding: last broker shutter aligned. The signal arch wakes.");
        GetTree().CreateTimer(1.4).Timeout += FinishUnlock;
    }

    private void FinishUnlock()
    {
        if (_phase != Phase.Unlocking)
        {
            return;
        }

        _phase = Phase.Complete;
        var join = GetTree().GetFirstNodeInGroup("chapter3_join") as Chapter3JoinDirector;
        join?.BeginAfterEncounter(_curiousExplorer);
        GD.Print("The Unbinding: broker vault is open. Vesper can join the party.");
    }

    private void OpenVaultGate()
    {
        if (_vaultGate == null)
        {
            return;
        }

        _vaultGate.CollisionLayer = 0;
        _vaultGate.CollisionMask = 0;
        foreach (var child in _vaultGate.GetChildren())
        {
            if (child is CollisionShape3D shape)
            {
                shape.Disabled = true;
            }
        }

        var fade = CreateTween();
        fade.TweenProperty(_vaultGate, "position:y", _vaultGate.Position.Y - 2.4f, 0.8f);
        var label = GetNodeOrNull<Node3D>("../TwilightBazaarLevel/VaultGateLabel");
        if (label != null)
        {
            label.Visible = false;
        }
    }

    private void LightArch()
    {
        if (_archGlow != null)
        {
            var tween = CreateTween();
            tween.TweenProperty(_archGlow, "light_energy", 3.8f, 0.7f);
        }

        if (_archMaterial != null)
        {
            _archMaterial.EmissionEnabled = true;
            _archMaterial.Emission = new Color(0.78f, 0.58f, 1f);
            _archMaterial.EmissionEnergyMultiplier = 2.8f;
        }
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
            return;
        }

        if (_phase == Phase.Ruffians && _flourish != null)
        {
            _player.PlaceAt(_flourish.GlobalPosition + new Vector3(0f, 0.12f, 1.15f));
            SnapCrew();
            OnFlourishUsed(_flourish);
            _verifyWait = 0.4f;
            return;
        }

        if (_phase != Phase.Puzzle)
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
                ? "The Unbinding: first Chapter 3 hint stayed gentle and did not solve a shutter."
                : "The Unbinding: first Chapter 3 hint changed a shutter; expected a readable clue only.");
            OnHintAsked(_hintLectern);
            _verifyWait = 0.35f;
            return;
        }

        if (!_verifyWantsHint)
        {
            _verifyHintDone = true;
        }

        var next = FirstUnsolvedShutter();
        if (next == null)
        {
            return;
        }

        _player.PlaceAt(next.GlobalPosition + new Vector3(0f, 0.12f, 1.15f));
        SnapCrew();
        next.StoryEnabled = true;
        next.CycleOnce();
        _verifyWait = 0.42f;
    }

    private void SnapCrew()
    {
        _bramble?.SnapToTarget();
        _orin?.SnapToTarget();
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

    private BazaarShutter? FirstUnsolvedShutter()
    {
        foreach (var shutter in _shutters)
        {
            if (shutter != null && !shutter.Aligned)
            {
                return shutter;
            }
        }

        return null;
    }

    private int CountAligned()
    {
        var count = 0;
        foreach (var shutter in _shutters)
        {
            if (shutter?.Aligned == true)
            {
                count++;
            }
        }

        return count;
    }

    public bool VerifyHintSatisfied => !_verifyWantsHint || _verifyHintDone;
}
