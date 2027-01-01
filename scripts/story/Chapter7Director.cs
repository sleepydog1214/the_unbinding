using System.Collections.Generic;
using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 7, the Syndicate Ambush: arrival at the Tollstone, Vane's three-voice hail, a one-press
/// repel, Vane towing The Lantern away, and the marooned crew steadying the Tollstone and lighting
/// its distress beacon.
/// </summary>
public partial class Chapter7Director : SceneDirector
{
    private enum Phase
    {
        Opening,
        Hail,
        Choice,
        Result,
        Repel,
        Repelling,
        Ambush,
        Marooned,
        Complete
    }

    private const float OpeningSettleSeconds = 3.2f;
    private const float RepelSeconds = 1.4f;
    private const float AmbushSeconds = 6f;
    private static readonly Vector3 TollstoneSpawn = new(0f, 0.12f, 8.1f);
    private static readonly Vector3 OpeningCameraFrom = new(-9f, 7.5f, 15f);
    private static readonly Vector3 OpeningLookAt = new(4f, 1.6f, -6f);

    private readonly Chapter7Mechanism _mechanism = new();
    private readonly List<Node3D> _boarders = [];
    private readonly List<Vector3> _boarderStarts = [];
    private readonly StoryInteractable?[] _anchors = new StoryInteractable?[Chapter7Mechanism.AnchorCount];
    private Phase _phase = Phase.Opening;
    private CompanionFollower? _orin;
    private CompanionFollower? _vesper;
    private TollstoneLevel? _level;
    private StoryInteractable? _driftLog;
    private StoryInteractable? _flourish;
    private StoryInteractable? _beacon;
    private StoryInteractable? _hintLectern;
    private StoryInteractable? _tollBarge;
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private Chapter7StoryRules.VaneChoice? _choice;
    private float _openingElapsed;
    private float _repelElapsed;
    private float _ambushElapsed;
    private float _verifyWait;
    private bool _verify;
    private bool _verifyHint;
    private int _verifyChoice = ChapterLaunch.DefaultChapter7Choice;
    private bool _hintRead;
    private bool _repelled;
    private bool _lanternTaken;
    private bool _handoffVerify;
    private bool _verifyComplete;
    private bool _bargeRead;
    private bool _bargeBoarded;

    public int AnchorsSet => _mechanism.AnchorsSet;
    public bool MilestoneComplete => _phase == Phase.Complete && _mechanism.IsComplete;
    public Chapter7StoryRules.VaneChoice? Choice => _choice;
    public bool CrewReady => Companion?.CompanionName == "Bramble"
        && _orin?.CompanionName == "Orin"
        && _vesper?.CompanionName == "Vesper";

    protected override string LevelName => "TollstoneLevel";

    public override void _Ready()
    {
        AddToGroup("chapter7_story");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);
        FlushPendingFeedback();

        switch (_phase)
        {
            case Phase.Opening:
                UpdateOpening(dt);
                if (WantsConfirm())
                {
                    FinishOpening();
                }

                break;
            case Phase.Hail:
            case Phase.Result:
                if (WantsConfirm())
                {
                    AdvanceLine();
                }

                break;
            case Phase.Choice:
                UpdateChoiceHighlight(ref _choiceHighlight, Chapter7StoryRules.ChoiceLabels.Length);
                if (WantsConfirm(choosing: true))
                {
                    Choose(_choiceHighlight);
                }

                break;
            case Phase.Repelling:
                UpdateRepel(dt);
                break;
            case Phase.Ambush:
                UpdateAmbush(dt);
                if (WantsConfirm())
                {
                    FinishAmbush();
                }

                break;
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_phase == Phase.Choice && TryReadChoiceKey(@event, Chapter7StoryRules.ChoiceLabels.Length, out var index))
        {
            Choose(index);
            GetViewport().SetInputAsHandled();
        }
    }

    private void BeginScene()
    {
        BindWorld();
        PrepareCrew();
        if (Captain != null)
        {
            Captain.RespawnPosition = TollstoneSpawn;
            Captain.PlaceAt(TollstoneSpawn);
            Captain.SetStoryLocked(true);
        }

        SnapCrew();
        StartCutsceneCamera("TollstoneOpeningCamera", 62f, OpeningCameraFrom, OpeningLookAt);
        Hud?.ShowOpeningBeat(Chapter7StoryRules.ArrivalText, SkipHint);
        ArmConfirm();
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print($"The Unbinding: Chapter 7 verify mode on, choice={_verifyChoice}.");
        }

        GD.Print("The Unbinding: Chapter 7 begins at the Tollstone. Bramble, Orin, and Vesper arrive with the captain.");
    }

    private void BindWorld()
    {
        BindCast();
        BindChoices(Choose);
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        _level = GetNodeOrNull<TollstoneLevel>($"../{LevelName}");
        _driftLog = LevelNode<StoryInteractable>("DriftLog");
        _flourish = LevelNode<StoryInteractable>("VesperFlourish");
        _beacon = LevelNode<StoryInteractable>("DistressBeacon");
        _hintLectern = LevelNode<StoryInteractable>("OrinDriftHint");
        _tollBarge = LevelNode<StoryInteractable>("TollBarge");
        for (var index = 0; index < Chapter7Mechanism.AnchorCount; index++)
        {
            var anchor = LevelNode<StoryInteractable>($"DriftAnchor{index + 1}");
            _anchors[index] = anchor;
            var anchorIndex = index;
            if (anchor != null)
            {
                anchor.Activated += _ => OnAnchorUsed(anchorIndex);
            }

            SetStoryEnabled(anchor, false);
        }

        Rebind(_driftLog, OnDriftLogUsed);
        Rebind(_flourish, OnFlourishUsed);
        Rebind(_beacon, OnBeaconUsed);
        Rebind(_hintLectern, OnHintUsed);
        Rebind(_tollBarge, OnTollBargeUsed);
        SetStoryEnabled(_tollBarge, false);
        SetStoryEnabled(_driftLog, false);
        SetStoryEnabled(_flourish, false);
        SetStoryEnabled(_beacon, false);
        SetStoryEnabled(_hintLectern, false);
        _verify = ChapterLaunch.IsChapter7VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter7HintRequested(OS.GetEnvironment);
        _verifyChoice = ChapterLaunch.ParseChapter7Choice(OS.GetEnvironment(ChapterLaunch.Chapter7ChoiceEnvVar));
        _handoffVerify = ChapterLaunch.IsChapter7ToChapter8VerifyRequested(OS.GetEnvironment);
    }

    private void PrepareCrew()
    {
        Companion?.BecomeBramble();
        _orin?.BecomeOrin();
        _vesper?.BecomeVesper();
        SetFollowing(Companion);
        SetFollowing(_orin);
        SetFollowing(_vesper);
    }

    private static void SetFollowing(CompanionFollower? companion)
    {
        if (companion == null)
        {
            return;
        }

        companion.FollowEnabled = true;
        companion.Visible = true;
    }

    private void SnapCrew()
    {
        Companion?.SnapToTarget();
        _orin?.SnapToTarget();
        _vesper?.SnapToTarget();
    }

    // Arrival

    private void UpdateOpening(float dt)
    {
        if (CutsceneCamera == null || CaptainCamera == null)
        {
            FinishOpening();
            return;
        }

        _openingElapsed += dt;
        var t = Mathf.Clamp(_openingElapsed / OpeningSettleSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        CutsceneCamera.GlobalPosition = OpeningCameraFrom.Lerp(CaptainCamera.GlobalPosition, t);
        var lookTo = Captain?.GlobalPosition + new Vector3(0f, 1.4f, -2.4f) ?? OpeningLookAt;
        CutsceneCamera.LookAt(OpeningLookAt.Lerp(lookTo, t), Vector3.Up);

        if (_openingElapsed >= OpeningSettleSeconds)
        {
            FinishOpening();
        }
    }

    private void FinishOpening()
    {
        if (_phase != Phase.Opening)
        {
            return;
        }

        EndCutsceneCamera();
        Hud?.HideOpeningBeat();
        BeginHail();
    }

    // Vane's hail and the dialogue wheel

    private void BeginHail()
    {
        _phase = Phase.Hail;
        _lineIndex = 0;
        _lines = Chapter7StoryRules.HailLines();
        if (Captain != null && _level != null)
        {
            FaceToward(Captain, _level.SkiffDeckPosition);
        }

        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Captain Vane hails the Tollstone from a gilded skiff.");
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Hail || _choice == null
            ? Chapter7StoryRules.HailSpeaker(_lineIndex)
            : Chapter7StoryRules.ResultSpeaker(_choice.Value, _lineIndex);
        Hud?.ShowDialogueLine(speaker, _lines[_lineIndex], ContinueHint);
        Captain?.SetMouseCaptured(false);
        Captain?.SetStoryLocked(true);
    }

    private void AdvanceLine()
    {
        if (_phase is not (Phase.Hail or Phase.Result))
        {
            return;
        }

        _lineIndex++;
        ArmConfirm();
        if (_lineIndex < _lines.Length)
        {
            ShowCurrentLine();
            return;
        }

        if (_phase == Phase.Hail)
        {
            ShowChoiceWheel();
            return;
        }

        FinishConversation();
    }

    private void ShowChoiceWheel()
    {
        _phase = Phase.Choice;
        _choiceHighlight = 0;
        Hud?.ShowDialogueChoices(
            "Captain",
            Chapter7StoryRules.ChoicePrompt,
            Chapter7StoryRules.ChoiceLabels,
            _choiceHighlight);
        Captain?.SetMouseCaptured(false);
        ArmConfirm();
        GD.Print("The Unbinding: Chapter 7 dialogue wheel ready.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        _choice = Chapter7StoryRules.ClampChoice(index);
        _phase = Phase.Result;
        _lineIndex = 0;
        _lines = Chapter7StoryRules.ResultLines(_choice.Value);
        if (Chapter7StoryRules.ChoiceAddsJournal(_choice.Value))
        {
            Hud?.ShowJournalNote(Chapter7StoryRules.CuriousJournalNote);
        }

        ShowCurrentLine();
        ArmConfirm();
        GD.Print($"The Unbinding: Chapter 7 choice — {_choice}.");
    }

    private void FinishConversation()
    {
        Hud?.HideDialogue();
        _phase = Phase.Repel;
        SpawnBoarders();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        SetStoryEnabled(_flourish, true);
        QueueFeedback(Chapter7StoryRules.RepelText, 10f);
        GD.Print("The Unbinding: Syndicate boarders are on the Tollstone deck. Vesper’s flourish is ready.");
    }

    // One-press repel

    private void SpawnBoarders()
    {
        var syndicateGold = new Color(0.78f, 0.6f, 0.2f);
        var positions = new[]
        {
            new Vector3(-1.6f, 0.12f, -4.6f),
            new Vector3(1.6f, 0.12f, -4.6f),
            new Vector3(0f, 0.12f, -6f)
        };

        for (var index = 0; index < positions.Length; index++)
        {
            var boarder = SpawnFigure($"SyndicateBoarder{index + 1}", "Syndicate boarder", positions[index], syndicateGold, 1.6f);
            if (Captain != null)
            {
                FaceToward(boarder, Captain.GlobalPosition);
            }

            _boarders.Add(boarder);
            _boarderStarts.Add(boarder.GlobalPosition);
        }
    }

    private void OnFlourishUsed(StoryInteractable _)
    {
        if (_phase != Phase.Repel || _repelled)
        {
            return;
        }

        _repelled = true;
        SetStoryEnabled(_flourish, false);
        _phase = Phase.Repelling;
        _repelElapsed = 0f;
        Captain?.SetStoryLocked(true);
        QueueFeedback(Chapter7StoryRules.RepelFeedback(_choice), 8f);
        GD.Print("The Unbinding: Chapter 7 heroic repel. Boarders float back onto Vane’s skiff. No fail wall.");
    }

    private void UpdateRepel(float dt)
    {
        _repelElapsed += dt;
        var t = Mathf.Clamp(_repelElapsed / RepelSeconds, 0f, 1f);
        var target = _level?.SkiffDeckPosition ?? TollstoneLevel.SkiffStart;
        for (var index = 0; index < _boarders.Count; index++)
        {
            var boarder = _boarders[index];
            if (!IsInstanceValid(boarder))
            {
                continue;
            }

            var arc = new Vector3(0f, Mathf.Sin(t * Mathf.Pi) * 3f, 0f);
            boarder.GlobalPosition = _boarderStarts[index].Lerp(target, t) + arc;
        }

        if (t >= 1f)
        {
            ClearBoarders();
            BeginAmbush();
        }
    }

    private void ClearBoarders()
    {
        foreach (var boarder in _boarders)
        {
            if (IsInstanceValid(boarder))
            {
                boarder.QueueFree();
            }
        }

        _boarders.Clear();
        _boarderStarts.Clear();
    }

    // Vane takes The Lantern

    private void BeginAmbush()
    {
        _phase = Phase.Ambush;
        _ambushElapsed = 0f;
        Captain?.SetStoryLocked(true);
        StartCutsceneCamera("AmbushCamera", 64f, new Vector3(-3.5f, 9f, 7f), new Vector3(10f, 1.2f, -10f));
        Hud?.ShowOpeningBeat(Chapter7StoryRules.AmbushText, SkipHint);
        ArmConfirm();
        GD.Print("The Unbinding: Vane’s snare chain bites The Lantern. The skiff tows her into the fog.");
    }

    private void UpdateAmbush(float dt)
    {
        _ambushElapsed += dt;
        var t = Mathf.Clamp(_ambushElapsed / AmbushSeconds, 0f, 1f);
        _level?.SetAmbushProgress(t);
        if (CutsceneCamera != null)
        {
            var lanternPosition = TollstoneLevel.LanternMooring.Lerp(TollstoneLevel.LanternMooring + new Vector3(16f, 0f, -34f), t);
            CutsceneCamera.LookAt(lanternPosition + new Vector3(0f, 1.2f, 0f), Vector3.Up);
        }

        if (t >= 1f)
        {
            FinishAmbush();
        }
    }

    private void FinishAmbush()
    {
        if (_phase != Phase.Ambush)
        {
            return;
        }

        _lanternTaken = true;
        _level?.SetAdrift();
        EndCutsceneCamera();
        Hud?.HideOpeningBeat();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        _phase = Phase.Marooned;
        SetStoryEnabled(_driftLog, true);
        foreach (var anchor in _anchors)
        {
            SetStoryEnabled(anchor, true);
        }

        SetStoryEnabled(_beacon, true);
        SetStoryEnabled(_hintLectern, true);
        SetStoryEnabled(_tollBarge, true);
        Hud?.ShowJournalNote("Chapter 7: Vane has taken The Lantern. The crew is marooned on the Tollstone, drifting in the fog.");
        QueueFeedback(Chapter7StoryRules.MaroonedText, 10f);
        GD.Print("The Unbinding: The Lantern is gone. The crew is marooned on the drifting Tollstone. The drift log, anchors, beacon, and optional hint are ready.");
    }

    // Marooned mechanism

    private void OnDriftLogUsed(StoryInteractable _)
    {
        _driftLog?.Rearm();
        if (_phase is not (Phase.Marooned or Phase.Complete))
        {
            return;
        }

        if (_mechanism.ReadDriftLog())
        {
            if (_driftLog != null)
            {
                _driftLog.Prompt = "Review the drift log";
                _driftLog.Feedback = Chapter7StoryRules.DriftLogFeedback;
            }

            Hud?.ShowJournalNote("Chapter 7: The drift log names three drift anchors: bow, keel, and stern. Any order will do.");
            GD.Print("The Unbinding: Chapter 7 drift log read; the three drift anchors are understood.");
        }

        QueueFeedback(Chapter7StoryRules.DriftLogFeedback, 10f);
    }

    private void OnAnchorUsed(int index)
    {
        var anchor = _anchors[index];
        anchor?.Rearm();
        if (_phase is not (Phase.Marooned or Phase.Complete))
        {
            return;
        }

        if (!_mechanism.DriftLogRead)
        {
            QueueFeedback(Chapter7StoryRules.AnchorNeedsLogFeedback, 8f);
            GD.Print("The Unbinding: Chapter 7 drift anchor waited for the drift log; no progress changed.");
            return;
        }

        if (!_mechanism.SetAnchor(index))
        {
            QueueFeedback(Chapter7StoryRules.AnchorAlreadySetFeedback, 6f);
            return;
        }

        _level?.SetAnchorSet(index, _mechanism.AnchorsSet);
        var feedback = Chapter7StoryRules.AnchorFeedback(_mechanism.AnchorsSet);
        if (anchor != null)
        {
            anchor.Prompt = Chapter7StoryRules.AnchorPrompt(index, true);
            anchor.Feedback = feedback;
        }

        QueueFeedback(feedback, 8f);
        GD.Print($"The Unbinding: Chapter 7 drift anchor {index + 1} set ({_mechanism.AnchorsSet}/{Chapter7Mechanism.AnchorCount}).");
        if (_mechanism.AnchorsHolding)
        {
            Hud?.ShowJournalNote("Chapter 7: All three drift anchors hold. The Tollstone rests in the current.");
            GD.Print("The Unbinding: Chapter 7 drift anchors hold; the distress beacon can be lit.");
        }
    }

    private void OnBeaconUsed(StoryInteractable _)
    {
        _beacon?.Rearm();
        if (_phase is not (Phase.Marooned or Phase.Complete))
        {
            return;
        }

        if (!_mechanism.AnchorsHolding)
        {
            QueueFeedback(Chapter7StoryRules.BeaconNeedsAnchorsFeedback(_mechanism.AnchorsSet), 8f);
            GD.Print("The Unbinding: Chapter 7 beacon waited for the drift anchors; no progress changed.");
            return;
        }

        if (_mechanism.LightBeacon())
        {
            _phase = Phase.Complete;
            _level?.SetBeaconLit();
            if (_beacon != null)
            {
                _beacon.Prompt = "Watch the distress beacon burn";
                _beacon.Feedback = Chapter7StoryRules.CompletionFeedback;
            }

            Hud?.ShowJournalNote(Chapter7StoryRules.CompletionJournalNote);
            GD.Print("The Unbinding: Chapter 7 Syndicate Ambush milestone complete; Vane took The Lantern, and the marooned crew steadied the Tollstone and lit its beacon.");
        }

        QueueFeedback(Chapter7StoryRules.CompletionFeedback, 10f);
    }

    private void OnTollBargeUsed(StoryInteractable _)
    {
        _tollBarge?.Rearm();
        if (_phase is not (Phase.Marooned or Phase.Complete) || _bargeBoarded)
        {
            return;
        }

        if (!Chapter7StoryRules.CanBoardTollBarge(_mechanism.IsComplete))
        {
            QueueFeedback(Chapter7StoryRules.TollBargeWaitsFeedback, 7f);
            GD.Print("The Unbinding: Chapter 7 toll-barge waited for the beacon; no progress changed.");
            return;
        }

        if (!_bargeRead)
        {
            _bargeRead = true;
            var lines = string.Join(" ", Chapter7StoryRules.TollBargeLines());
            if (_tollBarge != null)
            {
                _tollBarge.Prompt = Chapter7StoryRules.TollBargePrompt(true);
                _tollBarge.Feedback = lines;
            }

            QueueFeedback(lines, 12f);
            Hud?.ShowJournalNote("Chapter 7: An old toll-barge can carry the crew toward Vane’s anchorage and The Lantern.");
            GD.Print("The Unbinding: Chapter 7 toll-barge found. It can be boarded with a second interaction.");
            return;
        }

        _bargeBoarded = true;
        GD.Print("The Unbinding: Chapter 7 toll-barge boarded.");
        var staysInChapter7 = _verify && !_handoffVerify;
        if (Chapter7StoryRules.ShouldEnterChapter8AfterBarge(_bargeBoarded, staysInChapter7))
        {
            GD.Print("The Unbinding: leaving the Tollstone for Chapter 8, the Drift Breakout.");
            GetTree().ChangeSceneToFile(ChapterLaunch.Chapter8ScenePath);
            return;
        }

        QueueFeedback("The crew is aboard the toll-barge. The Tollstone milestone remains here.", 8f);
        GD.Print("The Unbinding: Chapter 7 verify kept the toll-barge at the Tollstone.");
    }

    private void OnHintUsed(StoryInteractable _)
    {
        _hintRead = true;
        _hintLectern?.Rearm();
        QueueFeedback(Chapter7StoryRules.MechanismHint(_mechanism), 8f);
        GD.Print("The Unbinding: Orin offered an optional Drift hint. Mechanism progress is unchanged.");
    }

    // Headless verify

    private void UpdateVerify(float dt)
    {
        if (_phase == Phase.Opening)
        {
            FinishOpening();
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _verifyWait = 0.3f;
        switch (_phase)
        {
            case Phase.Hail:
            case Phase.Result:
                ForceConfirmReady();
                AdvanceLine();
                return;
            case Phase.Choice:
                Choose(_verifyChoice);
                return;
            case Phase.Repel:
                InteractForVerify(_flourish);
                return;
            case Phase.Repelling:
                return;
            case Phase.Ambush:
                FinishAmbush();
                return;
            case Phase.Marooned:
                VerifyMarooned();
                return;
            case Phase.Complete:
                VerifyComplete();
                return;
        }
    }

    private void VerifyMarooned()
    {
        if (_verifyHint && !_hintRead)
        {
            InteractForVerify(_hintLectern);
            return;
        }

        if (!_mechanism.DriftLogRead)
        {
            InteractForVerify(_driftLog);
            return;
        }

        for (var index = 0; index < Chapter7Mechanism.AnchorCount; index++)
        {
            if (!_mechanism.IsAnchorSet(index))
            {
                InteractForVerify(_anchors[index]);
                return;
            }
        }

        InteractForVerify(_beacon);
    }

    private void VerifyComplete()
    {
        if (!_handoffVerify)
        {
            FinishVerify();
            return;
        }

        if (!_verifyComplete)
        {
            _verifyComplete = FinishVerify(handoff: true);
            if (!_verifyComplete)
            {
                return;
            }
        }

        if (!_bargeBoarded)
        {
            InteractForVerify(_tollBarge);
        }
    }

    private void InteractForVerify(StoryInteractable? interactable)
    {
        if (interactable == null)
        {
            return;
        }

        Captain?.PlaceAt(interactable.GlobalPosition + new Vector3(0f, 0.12f, 1.7f));
        SnapCrew();
        interactable.Interact();
    }

    private bool FinishVerify(bool handoff = false)
    {
        var ready = CrewReady && _choice != null && _repelled && _lanternTaken
            && _mechanism.DriftLogRead && _mechanism.AnchorsHolding && _mechanism.IsComplete
            && (!_verifyHint || _hintRead) && _phase == Phase.Complete && (!handoff || _tollBarge != null);
        GD.Print(ready
            ? $"The Unbinding: Chapter 7 verify finished after Vane’s hail, the repel, the lost Lantern, three drift anchors, the beacon, and all companions. choice={_choice} hint={_hintRead}."
            : $"The Unbinding: Chapter 7 verify finished with a missing beat. crew={CrewReady} choice={_choice} repel={_repelled} lantern={_lanternTaken} log={_mechanism.DriftLogRead} anchors={_mechanism.AnchorsSet} beacon={_mechanism.IsComplete} hint={_hintRead}.");
        if (!ready || !handoff)
        {
            GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
        }

        return ready;
    }
}
