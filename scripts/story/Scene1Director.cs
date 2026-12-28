using Godot;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 1: opening camera settle, Vane's ambush, three-voice dialogue wheel,
/// and the alley gate that always opens toward the catwalks.
/// </summary>
public partial class Scene1Director : Chapter1Director
{
    private enum Phase
    {
        Opening,
        Intro,
        Choice,
        Result,
        OpeningGate,
        Complete
    }

    private const float OpeningSettleSeconds = 4.2f;

    private Phase _phase = Phase.Opening;
    private AlleyGate? _gate;
    private Node3D? _compassKey;
    private MeshInstance3D? _compassMesh;
    private StandardMaterial3D? _compassMaterial;
    private Node3D? _dyeCask;
    private readonly System.Collections.Generic.List<Node3D> _cast = [];
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private float _openingElapsed;
    private float _humTime;
    private string? _journalNote;
    private bool _smokeSpawned;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice = 1;
    private bool _verifyWalking;
    private bool _verifyGrounded;
    private bool _launchingChapter2;

    public override void _Ready()
    {
        AddToGroup("scene1");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);
        PulseCompassKey(dt);

        if (_launchingChapter2)
        {
            return;
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }

        if (_phase == Phase.Complete)
        {
            return;
        }

        if (_phase == Phase.Opening)
        {
            UpdateOpening(dt);
        }

        if (_phase == Phase.Choice)
        {
            UpdateChoiceHighlight(ref _choiceHighlight, Chapter1StoryRules.Scene1ChoiceLabels.Length);
        }

        if (WantsConfirm(choosing: _phase == Phase.Choice))
        {
            HandleConfirm();
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        if (TryReadChoiceKey(@event, 3, out var index))
        {
            Choose(index);
            GetViewport().SetInputAsHandled();
        }
    }

    private void BeginScene()
    {
        BindCast();
        _gate = LevelNode<AlleyGate>("AlleyGate");
        _compassKey = LevelNode<Node3D>("CompassKey");
        _dyeCask = LevelNode<Node3D>("DyeCask");
        _compassMesh = _compassKey?.GetNodeOrNull<MeshInstance3D>("Mesh");
        _compassMaterial = _compassMesh?.MaterialOverride as StandardMaterial3D;

        BindChoices(Choose);

        if (Captain != null)
        {
            Captain.SetStoryLocked(true);
            Captain.GlobalPosition = new Vector3(-1.15f, 0.1f, 8.15f);
            FaceToward(Captain, new Vector3(-3.2f, 0.1f, 7.5f));
        }

        if (ChapterLaunch.ShouldLaunchChapter3FromMain(ReadEnv, OS.GetCmdlineArgs())
            || ChapterLaunch.ShouldLaunchChapter3FromMain(ReadEnv, OS.GetCmdlineUserArgs()))
        {
            _launchingChapter2 = true;
            _phase = Phase.Complete;
            GD.Print("The Unbinding: launching Chapter 3, The Twilight Bazaar.");
            GetTree().ChangeSceneToFile(ChapterLaunch.Chapter3ScenePath);
            return;
        }

        if (ChapterLaunch.ShouldLaunchChapter2FromMain(ReadEnv, OS.GetCmdlineArgs())
            || ChapterLaunch.ShouldLaunchChapter2FromMain(ReadEnv, OS.GetCmdlineUserArgs()))
        {
            _launchingChapter2 = true;
            _phase = Phase.Complete;
            GD.Print("The Unbinding: launching Chapter 2, The Sunken Library.");
            GetTree().ChangeSceneToFile(ChapterLaunch.Chapter2ScenePath);
            return;
        }

        StartOpeningCamera();
        Hud?.ShowOpeningBeat(
            "The compass key hums.",
            SkipHint);
        _verify = VerifyOptions.IsEnabled(ReadEnv);
        _verifyChoice = VerifyOptions.ParseScene1Choice(OS.GetEnvironment("UNBINDING_VERIFY_CHOICE"));

        if (_verify)
        {
            _verifyWait = 0.7f;
            GD.Print($"The Unbinding: Scene 1 verify mode on, choice={_verifyChoice}.");
        }

        GD.Print("The Unbinding: Scene 1 opening — camera settles behind the captain at the relic stall.");
        GD.Print(_gate != null
            ? "The Unbinding: alley gate is closed at the start of Scene 1."
            : "The Unbinding: alley gate missing.");
        GD.Print(_compassKey != null
            ? "The Unbinding: compass key is humming at the relic stall."
            : "The Unbinding: compass key missing.");
    }

    private void StartOpeningCamera()
    {
        StartCutsceneCamera("OpeningCamera", 62f, new Vector3(5.4f, 5.6f, 13.4f), new Vector3(-2.4f, 1.3f, 7.2f));
    }

    private void UpdateOpening(float dt)
    {
        _openingElapsed += dt;
        if (CutsceneCamera == null || CaptainCamera == null)
        {
            FinishOpening();
            return;
        }

        var t = Mathf.Clamp(_openingElapsed / OpeningSettleSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        var fromPos = new Vector3(5.4f, 5.6f, 13.4f);
        var toPos = CaptainCamera.GlobalPosition;
        CutsceneCamera.GlobalPosition = fromPos.Lerp(toPos, t);
        var lookFrom = new Vector3(-2.4f, 1.3f, 7.2f);
        var lookTo = Captain?.GlobalPosition + new Vector3(0f, 1.4f, -2.5f) ?? lookFrom;
        CutsceneCamera.LookAt(lookFrom.Lerp(lookTo, t), Vector3.Up);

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

        if (Captain != null)
        {
            FaceToward(Captain, new Vector3(0f, 0.1f, -12f));
        }

        Hud?.HideOpeningBeat();
        SpawnCast();
        _phase = Phase.Intro;
        _lines =
        [
            "Three Gilded Syndicate ruffians step out of the fog, led by Captain Vane.",
            "Hand over the Wayfarer key, friend. You have no idea what you are holding, and I hate ruining a good coat over paperwork."
        ];
        _lineIndex = 0;
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Captain Vane and the Gilded Syndicate corner the captain.");
    }

    private void SpawnCast()
    {
        AddToCast("CaptainVane", "Captain Vane", new Vector3(0f, 0f, -11.4f), new Color(0.55f, 0.18f, 0.16f), 1.9f);
        AddToCast("ScoutA", "Syndicate Scout", new Vector3(-1.7f, 0f, -10.6f), new Color(0.32f, 0.28f, 0.24f), 1.7f);
        AddToCast("ScoutB", "Syndicate Scout", new Vector3(1.7f, 0f, -10.6f), new Color(0.32f, 0.28f, 0.24f), 1.7f);
        AddToCast("ScoutC", "Syndicate Scout", new Vector3(0.15f, 0f, -12.3f), new Color(0.28f, 0.26f, 0.22f), 1.65f);
    }

    private void AddToCast(string name, string label, Vector3 position, Color color, float height)
    {
        var figure = SpawnFigure(name, label, position, color, height);
        if (Captain != null)
        {
            FaceToward(figure, Captain.GlobalPosition);
        }

        _cast.Add(figure);
    }

    /// <summary>Scene 2 spawns its own chase crew, so the ambush cast must not stay behind in the alley.</summary>
    private void ClearCast()
    {
        foreach (var figure in _cast)
        {
            figure.QueueFree();
        }

        _cast.Clear();
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Intro && _lineIndex == 1
            ? "Captain Vane"
            : _phase == Phase.Result
                ? ResultSpeaker()
                : "Cloud-Port Alley";
        Hud?.ShowDialogueLine(speaker, _lines[_lineIndex], ContinueHint);
        Captain?.SetMouseCaptured(false);
    }

    private string ResultSpeaker()
    {
        return Story.Scene1Choice == null
            ? "Cloud-Port Alley"
            : Chapter1StoryRules.Scene1ResultSpeaker(Story.Scene1Choice.Value, _lineIndex);
    }

    private void HandleConfirm()
    {
        switch (_phase)
        {
            case Phase.Opening:
                FinishOpening();
                break;
            case Phase.Intro:
            case Phase.Result:
                AdvanceLine();
                break;
            case Phase.Choice:
                Choose(_choiceHighlight);
                break;
        }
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

        if (_phase == Phase.Intro)
        {
            ShowChoiceWheel();
            return;
        }

        if (_phase == Phase.Result)
        {
            BeginOpenGate();
        }
    }

    private void ShowChoiceWheel()
    {
        _phase = Phase.Choice;
        _choiceHighlight = 0;
        Hud?.ShowDialogueChoices(
            "Captain",
            Chapter1StoryRules.Scene1ChoicePrompt,
            Chapter1StoryRules.Scene1ChoiceLabels,
            _choiceHighlight);
        Captain?.SetMouseCaptured(false);
        ArmConfirm();
        GD.Print("The Unbinding: Scene 1 dialogue wheel ready.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        Story.Scene1Choice = Chapter1StoryRules.ClampScene1Choice(index);
        _phase = Phase.Result;
        _lineIndex = 0;
        _lines = Chapter1StoryRules.Scene1ResultLines(Story.Scene1Choice.Value);
        ApplyChoiceFlavour(Story.Scene1Choice.Value);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print($"The Unbinding: Scene 1 choice — {Story.Scene1Choice}.");
    }

    private void ApplyChoiceFlavour(Chapter1StoryRules.Scene1Choice choice)
    {
        switch (choice)
        {
            case Chapter1StoryRules.Scene1Choice.CuriousExplorer:
                _journalNote = Chapter1StoryRules.CuriousJournalNote;
                Hud?.ShowJournalNote(_journalNote);
                break;
            case Chapter1StoryRules.Scene1Choice.DirectPragmatic:
                SpawnGoldenSmoke();
                KickDyeCask();
                break;
        }

        StumbleCast();
    }

    private void StumbleCast()
    {
        foreach (var figure in _cast)
        {
            var side = figure.GlobalPosition.X >= 0f ? 1f : -1f;
            if (Mathf.Abs(figure.GlobalPosition.X) < 0.2f)
            {
                side = figure.Name == "CaptainVane" ? -1f : 1f;
            }

            var tween = figure.CreateTween();
            tween.TweenProperty(figure, "position", figure.Position + new Vector3(side * 2.4f, 0f, 0.6f), 0.9f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.Out);
        }
    }

    private void KickDyeCask()
    {
        if (_dyeCask == null)
        {
            return;
        }

        var tween = CreateTween();
        tween.TweenProperty(_dyeCask, "position", _dyeCask.Position + new Vector3(-1.1f, 0.15f, -1.4f), 0.45f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.Out);
    }

    private void SpawnGoldenSmoke()
    {
        if (_smokeSpawned)
        {
            return;
        }

        _smokeSpawned = true;
        var smoke = new CpuParticles3D
        {
            Name = "GoldenSmoke",
            Position = new Vector3(2.2f, 0.6f, 5.4f),
            Emitting = true,
            Amount = 28,
            Lifetime = 2.4f,
            OneShot = false,
            Explosiveness = 0.15f,
            Direction = new Vector3(0f, 1f, 0f),
            Spread = 40f,
            InitialVelocityMin = 0.6f,
            InitialVelocityMax = 1.4f,
            Gravity = new Vector3(0f, 0.15f, 0f),
            ScaleAmountMin = 0.35f,
            ScaleAmountMax = 0.8f,
            Color = new Color(1f, 0.84f, 0.38f, 0.55f),
            Mesh = new SphereMesh { Radius = 0.16f, Height = 0.32f }
        };
        AddChild(smoke);
        GD.Print("The Unbinding: harmless golden smoke fills the alley.");
    }

    private void BeginOpenGate()
    {
        _phase = Phase.OpeningGate;
        Hud?.HideDialogue();
        _gate?.Open();
        GetTree().CreateTimer(1.2).Timeout += FinishScene;
    }

    private void FinishScene()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        ClearCast();
        Hud?.HideDialogue();
        if (!string.IsNullOrEmpty(_journalNote))
        {
            Hud?.ShowJournalNote(_journalNote);
        }

        Hud?.ShowFeedback("The alley gate is open. Walk through to the catwalks.");
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        var scene2 = FirstInGroup<Scene2Director>("scene2");
        scene2?.BeginFromAlley();
        GD.Print("The Unbinding: Scene 1 complete. The player can walk through the opened gate.");
        if (_verify && !VerifyOptions.ContinuesPast(ReadEnv, 1))
        {
            _verifyWalking = true;
            _verifyWait = 0.2f;
        }
    }

    private void UpdateVerify(float dt)
    {
        if (_verifyWalking)
        {
            if (Captain == null)
            {
                return;
            }

            Input.ActionPress("move_forward");
            if (Captain.GlobalPosition.Z <= -15.0f)
            {
                Input.ActionRelease("move_forward");
                var gateOpen = _gate?.IsOpen == true;
                var castCleared = GetNodeOrNull("CaptainVane") == null && GetNodeOrNull("ScoutA") == null;
                var ready = gateOpen && castCleared && _verifyGrounded;
                GD.Print(ready
                    ? $"The Unbinding: verify walked onto the catwalk at z={Captain.GlobalPosition.Z:0.00}."
                    : $"The Unbinding: verify reached the catwalk with a missing beat. gateOpen={gateOpen} castCleared={castCleared} grounded={_verifyGrounded}.");
                GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
                _verifyWalking = false;
            }

            return;
        }

        if (_phase is Phase.OpeningGate or Phase.Complete)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _verifyWait = 0.55f;
        ForceConfirmReady();

        if (_phase == Phase.Choice)
        {
            // The captain spawns just above the alley floor and must settle while story-locked.
            _verifyGrounded = Captain?.IsOnFloor() == true;
            Choose(_verifyChoice);
            return;
        }

        HandleConfirm();
    }

    private static string? ReadEnv(string name)
    {
        return OS.GetEnvironment(name);
    }

    private void PulseCompassKey(float dt)
    {
        if (_compassMaterial == null)
        {
            return;
        }

        _humTime += dt;
        var pulse = 1.6f + Mathf.Sin(_humTime * 4.2f) * 0.7f;
        _compassMaterial.EmissionEnabled = true;
        _compassMaterial.Emission = new Color(1f, 0.82f, 0.35f);
        _compassMaterial.EmissionEnergyMultiplier = pulse;
        if (_compassKey != null)
        {
            _compassKey.RotateY(dt * 0.7f);
        }
    }
}
