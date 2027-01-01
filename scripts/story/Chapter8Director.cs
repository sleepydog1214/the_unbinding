using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 8, the Drift Breakout: the toll-barge reaches the Gilded Anchorage, Marrow answers in
/// three voices and looks away, the crew reads the ledger, opens three snare clamps, takes the
/// helm, and The Lantern sails out into the Drift.
/// </summary>
public partial class Chapter8Director : SceneDirector
{
    private enum Phase
    {
        Opening,
        Meeting,
        Choice,
        Result,
        Free,
        Breakout,
        Complete
    }

    private const float OpeningSettleSeconds = 3.2f;
    private const float BreakoutSeconds = 6f;
    private static readonly Vector3 AnchorageSpawn = new(0f, 0.12f, 8.1f);
    private static readonly Vector3 OpeningCameraFrom = new(-8f, 7f, 16f);
    private static readonly Vector3 OpeningLookAt = new(8f, 1.6f, -6f);

    private readonly Chapter8Mechanism _mechanism = new();
    private readonly StoryInteractable?[] _clamps = new StoryInteractable?[Chapter8Mechanism.ClampCount];
    private Phase _phase = Phase.Opening;
    private CompanionFollower? _orin;
    private CompanionFollower? _vesper;
    private GildedAnchorageLevel? _level;
    private Node3D? _marrow;
    private StoryInteractable? _ledger;
    private StoryInteractable? _helm;
    private StoryInteractable? _hintLectern;
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private Chapter8StoryRules.MarrowChoice? _choice;
    private float _openingElapsed;
    private float _breakoutElapsed;
    private float _verifyWait;
    private bool _verify;
    private bool _verifyHint;
    private int _verifyChoice = ChapterLaunch.DefaultChapter8Choice;
    private bool _hintRead;

    public int ClampsReleased => _mechanism.ClampsReleased;
    public bool MilestoneComplete => _phase == Phase.Complete && _mechanism.IsComplete;
    public Chapter8StoryRules.MarrowChoice? Choice => _choice;
    public bool CrewReady => Companion?.CompanionName == "Bramble"
        && _orin?.CompanionName == "Orin"
        && _vesper?.CompanionName == "Vesper";

    protected override string LevelName => "GildedAnchorageLevel";

    public override void _Ready()
    {
        AddToGroup("chapter8_story");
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
            case Phase.Meeting:
            case Phase.Result:
                if (WantsConfirm())
                {
                    AdvanceLine();
                }

                break;
            case Phase.Choice:
                UpdateChoiceHighlight(ref _choiceHighlight, Chapter8StoryRules.ChoiceLabels.Length);
                if (WantsConfirm(choosing: true))
                {
                    Choose(_choiceHighlight);
                }

                break;
            case Phase.Breakout:
                UpdateBreakout(dt);
                if (WantsConfirm())
                {
                    FinishBreakout();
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
        if (_phase == Phase.Choice && TryReadChoiceKey(@event, Chapter8StoryRules.ChoiceLabels.Length, out var index))
        {
            Choose(index);
            GetViewport().SetInputAsHandled();
        }
    }

    private void BeginScene()
    {
        BindWorld();
        PrepareCrew();
        _marrow = SpawnFigure("Marrow", "Marrow", GildedAnchorageLevel.MarrowPosition, new Color(0.5f, 0.42f, 0.3f), 1.5f);
        if (Captain != null)
        {
            Captain.RespawnPosition = AnchorageSpawn;
            Captain.PlaceAt(AnchorageSpawn);
            Captain.SetStoryLocked(true);
            FaceToward(_marrow, Captain.GlobalPosition);
        }

        SnapCrew();
        StartCutsceneCamera("AnchorageOpeningCamera", 62f, OpeningCameraFrom, OpeningLookAt);
        Hud?.ShowOpeningBeat(Chapter8StoryRules.ArrivalText, SkipHint);
        ArmConfirm();
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print($"The Unbinding: Chapter 8 verify mode on, choice={_verifyChoice}.");
        }

        GD.Print("The Unbinding: Chapter 8 begins at the Gilded Anchorage. Bramble, Orin, and Vesper arrive on the toll-barge with the captain.");
    }

    private void BindWorld()
    {
        BindCast();
        BindChoices(Choose);
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        _level = GetNodeOrNull<GildedAnchorageLevel>($"../{LevelName}");
        _ledger = LevelNode<StoryInteractable>("HarbormasterLedger");
        _helm = LevelNode<StoryInteractable>("LanternHelm");
        _hintLectern = LevelNode<StoryInteractable>("OrinAnchorageHint");
        for (var index = 0; index < Chapter8Mechanism.ClampCount; index++)
        {
            var clamp = LevelNode<StoryInteractable>($"SnareClamp{index + 1}");
            _clamps[index] = clamp;
            var clampIndex = index;
            if (clamp != null)
            {
                clamp.Activated += _ => OnClampUsed(clampIndex);
            }

            SetStoryEnabled(clamp, false);
        }

        Rebind(_ledger, OnLedgerUsed);
        Rebind(_helm, OnHelmUsed);
        Rebind(_hintLectern, OnHintUsed);
        SetStoryEnabled(_ledger, false);
        SetStoryEnabled(_helm, false);
        SetStoryEnabled(_hintLectern, false);
        _verify = ChapterLaunch.IsChapter8VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter8HintRequested(OS.GetEnvironment);
        _verifyChoice = ChapterLaunch.ParseChapter8Choice(OS.GetEnvironment(ChapterLaunch.Chapter8ChoiceEnvVar));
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
        BeginMeeting();
    }

    // Marrow and the dialogue wheel

    private void BeginMeeting()
    {
        _phase = Phase.Meeting;
        _lineIndex = 0;
        _lines = Chapter8StoryRules.MeetingLines();
        if (Captain != null && _marrow != null)
        {
            FaceToward(Captain, _marrow.GlobalPosition);
        }

        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Marrow, a Syndicate dockhand, greets the crew at the Gilded Anchorage.");
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Meeting || _choice == null
            ? Chapter8StoryRules.MeetingSpeaker(_lineIndex)
            : Chapter8StoryRules.ResultSpeaker(_choice.Value, _lineIndex);
        Hud?.ShowDialogueLine(speaker, _lines[_lineIndex], ContinueHint);
        Captain?.SetMouseCaptured(false);
        Captain?.SetStoryLocked(true);
    }

    private void AdvanceLine()
    {
        if (_phase is not (Phase.Meeting or Phase.Result))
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

        if (_phase == Phase.Meeting)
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
            Chapter8StoryRules.ChoicePrompt,
            Chapter8StoryRules.ChoiceLabels,
            _choiceHighlight);
        Captain?.SetMouseCaptured(false);
        ArmConfirm();
        GD.Print("The Unbinding: Chapter 8 dialogue wheel ready.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        _choice = Chapter8StoryRules.ClampChoice(index);
        _phase = Phase.Result;
        _lineIndex = 0;
        _lines = Chapter8StoryRules.ResultLines(_choice.Value);
        if (Chapter8StoryRules.ChoiceAddsJournal(_choice.Value))
        {
            Hud?.ShowJournalNote(Chapter8StoryRules.CuriousJournalNote);
        }

        ShowCurrentLine();
        ArmConfirm();
        GD.Print($"The Unbinding: Chapter 8 choice — {_choice}.");
    }

    private void FinishConversation()
    {
        Hud?.HideDialogue();
        _phase = Phase.Free;
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        SetStoryEnabled(_ledger, true);
        foreach (var clamp in _clamps)
        {
            SetStoryEnabled(clamp, true);
        }

        SetStoryEnabled(_helm, true);
        SetStoryEnabled(_hintLectern, true);
        QueueFeedback(Chapter8StoryRules.FreeText, 10f);
        GD.Print("The Unbinding: Chapter 8 anchorage control returns. The ledger, snare clamps, helm, and optional hint are ready.");
    }

    // Freeing The Lantern

    private void OnLedgerUsed(StoryInteractable _)
    {
        _ledger?.Rearm();
        if (_phase is not (Phase.Free or Phase.Complete))
        {
            return;
        }

        if (_mechanism.ReadLedger())
        {
            if (_ledger != null)
            {
                _ledger.Prompt = "Review the harbormaster’s ledger";
                _ledger.Feedback = Chapter8StoryRules.LedgerFeedback;
            }

            Hud?.ShowJournalNote("Chapter 8: The ledger names three snare clamps on The Lantern: bow, midships, and stern. Any order will do.");
            GD.Print("The Unbinding: Chapter 8 ledger read; the three snare clamps are understood.");
        }

        QueueFeedback(Chapter8StoryRules.LedgerFeedback, 10f);
    }

    private void OnClampUsed(int index)
    {
        var clamp = _clamps[index];
        clamp?.Rearm();
        if (_phase is not (Phase.Free or Phase.Complete))
        {
            return;
        }

        if (!_mechanism.LedgerRead)
        {
            QueueFeedback(Chapter8StoryRules.ClampNeedsLedgerFeedback, 8f);
            GD.Print("The Unbinding: Chapter 8 snare clamp waited for the ledger; no progress changed.");
            return;
        }

        if (!_mechanism.ReleaseClamp(index))
        {
            QueueFeedback(Chapter8StoryRules.ClampAlreadyReleasedFeedback, 6f);
            return;
        }

        _level?.SetClampReleased(index, _mechanism.ClampsReleased);
        var feedback = Chapter8StoryRules.ClampFeedback(_mechanism.ClampsReleased);
        if (clamp != null)
        {
            clamp.Prompt = Chapter8StoryRules.ClampPrompt(index, true);
            clamp.Feedback = feedback;
        }

        QueueFeedback(feedback, 8f);
        GD.Print($"The Unbinding: Chapter 8 snare clamp {index + 1} released ({_mechanism.ClampsReleased}/{Chapter8Mechanism.ClampCount}).");
        if (_mechanism.LanternFree)
        {
            Hud?.ShowJournalNote("Chapter 8: All three snare clamps are open. The Lantern floats free at the pier.");
            GD.Print("The Unbinding: Chapter 8 snare clamps open; the helm can be taken.");
        }
    }

    private void OnHelmUsed(StoryInteractable _)
    {
        _helm?.Rearm();
        if (_phase != Phase.Free)
        {
            return;
        }

        if (!_mechanism.LanternFree)
        {
            QueueFeedback(Chapter8StoryRules.HelmNeedsClampsFeedback(_mechanism.ClampsReleased), 8f);
            GD.Print("The Unbinding: Chapter 8 helm waited for the snare clamps; no progress changed.");
            return;
        }

        if (_mechanism.TakeHelm())
        {
            BeginBreakout();
        }
    }

    private void OnHintUsed(StoryInteractable _)
    {
        _hintRead = true;
        _hintLectern?.Rearm();
        QueueFeedback(Chapter8StoryRules.MechanismHint(_mechanism), 8f);
        GD.Print("The Unbinding: Orin offered an optional anchorage hint. Mechanism progress is unchanged.");
    }

    // Breakout

    private void BeginBreakout()
    {
        _phase = Phase.Breakout;
        _breakoutElapsed = 0f;
        SetStoryEnabled(_helm, false);
        Captain?.SetStoryLocked(true);
        StartCutsceneCamera("BreakoutCamera", 64f, new Vector3(-2f, 8f, 6f), GildedAnchorageLevel.LanternMooring + new Vector3(0f, 1.4f, 0f));
        Hud?.ShowOpeningBeat(Chapter8StoryRules.BreakoutText, SkipHint);
        ArmConfirm();
        GD.Print("The Unbinding: The captain takes the helm. Bramble wakes the sails and The Lantern slips her moorings.");
    }

    private void UpdateBreakout(float dt)
    {
        _breakoutElapsed += dt;
        var t = Mathf.Clamp(_breakoutElapsed / BreakoutSeconds, 0f, 1f);
        _level?.SetBreakoutProgress(t);
        if (CutsceneCamera != null)
        {
            var eased = t * t * (3f - 2f * t);
            var lantern = GildedAnchorageLevel.LanternMooring + GildedAnchorageLevel.BreakoutOffset * eased;
            CutsceneCamera.LookAt(lantern + new Vector3(0f, 1.4f, 0f), Vector3.Up);
        }

        if (t >= 1f)
        {
            FinishBreakout();
        }
    }

    private void FinishBreakout()
    {
        if (_phase != Phase.Breakout)
        {
            return;
        }

        _level?.SetUnderWay();
        EndCutsceneCamera();
        Hud?.HideOpeningBeat();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        _phase = Phase.Complete;
        if (_helm != null)
        {
            _helm.Prompt = "Watch The Lantern sail";
            _helm.Feedback = Chapter8StoryRules.CompletionFeedback;
        }

        Hud?.ShowJournalNote(Chapter8StoryRules.CompletionJournalNote);
        QueueFeedback(Chapter8StoryRules.CompletionFeedback, 10f);
        GD.Print("The Unbinding: Chapter 8 Drift Breakout milestone complete; Marrow looked away, the clamps opened, and The Lantern sailed free with the crew.");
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
            case Phase.Meeting:
            case Phase.Result:
                ForceConfirmReady();
                AdvanceLine();
                return;
            case Phase.Choice:
                Choose(_verifyChoice);
                return;
            case Phase.Free:
                VerifyFree();
                return;
            case Phase.Breakout:
                FinishBreakout();
                return;
            case Phase.Complete:
                FinishVerify();
                return;
        }
    }

    private void VerifyFree()
    {
        if (_verifyHint && !_hintRead)
        {
            InteractForVerify(_hintLectern);
            return;
        }

        if (!_mechanism.LedgerRead)
        {
            InteractForVerify(_ledger);
            return;
        }

        for (var index = 0; index < Chapter8Mechanism.ClampCount; index++)
        {
            if (!_mechanism.IsClampReleased(index))
            {
                InteractForVerify(_clamps[index]);
                return;
            }
        }

        InteractForVerify(_helm);
    }

    private void InteractForVerify(StoryInteractable? interactable)
    {
        if (interactable == null)
        {
            return;
        }

        Captain?.PlaceAt(interactable.GlobalPosition + new Vector3(-1.7f, 0.12f, 0f));
        SnapCrew();
        interactable.Interact();
    }

    private void FinishVerify()
    {
        var ready = CrewReady && _choice != null && _mechanism.LedgerRead && _mechanism.LanternFree
            && _mechanism.IsComplete && (!_verifyHint || _hintRead) && _phase == Phase.Complete;
        GD.Print(ready
            ? $"The Unbinding: Chapter 8 verify finished after Marrow’s greeting, the ledger, three snare clamps, the helm, the breakout, and all companions. choice={_choice} hint={_hintRead}."
            : $"The Unbinding: Chapter 8 verify finished with a missing beat. crew={CrewReady} choice={_choice} ledger={_mechanism.LedgerRead} clamps={_mechanism.ClampsReleased} helm={_mechanism.IsComplete} hint={_hintRead}.");
        GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
    }
}
