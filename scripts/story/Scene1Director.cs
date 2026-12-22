using Godot;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 1 Scene 1: opening camera settle, Vane's ambush, three-voice dialogue wheel,
/// and the alley gate that always opens toward the catwalks.
/// </summary>
public partial class Scene1Director : Node3D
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

    private const float ConfirmCooldownSeconds = 0.4f;
    private const float OpeningSettleSeconds = 4.2f;

    private Phase _phase = Phase.Opening;
    private PlayerController? _player;
    private HudController? _hud;
    private Camera3D? _playerCamera;
    private Camera3D? _openingCamera;
    private AlleyGate? _gate;
    private Node3D? _compassKey;
    private MeshInstance3D? _compassMesh;
    private StandardMaterial3D? _compassMaterial;
    private Node3D? _dyeCask;
    private readonly System.Collections.Generic.List<Node3D> _cast = [];
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private float _confirmCooldown;
    private bool _awaitingConfirmRelease;
    private bool _navHeld;
    private float _openingElapsed;
    private float _humTime;
    private Scene1Choice? _choice;
    private string? _journalNote;
    private bool _smokeSpawned;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice = 1;
    private bool _verifyWalking;

    public bool ChoseCuriousExplorer => _choice == Scene1Choice.CuriousExplorer;
    public bool ChoseDirectPragmatic => _choice == Scene1Choice.DirectPragmatic;
    public bool ChoseDashingSwashbuckler => _choice == Scene1Choice.DashingSwashbuckler;

    public override void _Ready()
    {
        AddToGroup("scene1");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmCooldown = Mathf.Max(0f, _confirmCooldown - dt);
        PulseCompassKey(dt);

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
            UpdateChoiceNavigation();
        }

        if (WantsConfirm())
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
            else if (key.PhysicalKeycode is Key.Key3 or Key.Kp3)
            {
                Choose(2);
                GetViewport().SetInputAsHandled();
            }
        }
    }

    private void BeginScene()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _gate = GetNodeOrNull<AlleyGate>("../GreyboxLevel/AlleyGate");
        _compassKey = GetNodeOrNull<Node3D>("../GreyboxLevel/CompassKey");
        _dyeCask = GetNodeOrNull<Node3D>("../GreyboxLevel/DyeCask");
        _compassMesh = _compassKey?.GetNodeOrNull<MeshInstance3D>("Mesh");
        _compassMaterial = _compassMesh?.MaterialOverride as StandardMaterial3D;
        _playerCamera = _player?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");

        if (_hud != null)
        {
            _hud.DialogueChoicePressed += Choose;
        }

        if (_player != null)
        {
            _player.SetStoryLocked(true);
            _player.GlobalPosition = new Vector3(-1.15f, 0.1f, 8.15f);
            FaceToward(_player, new Vector3(-3.2f, 0.1f, 7.5f));
        }

        StartOpeningCamera();
        _hud?.ShowOpeningBeat(
            "The compass key hums.",
            "Space  /  Click  /  A     Skip");
        _verify = OS.GetEnvironment("UNBINDING_VERIFY_SCENE1") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE2") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") == "1"
            || OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") == "1";
        if (int.TryParse(OS.GetEnvironment("UNBINDING_VERIFY_CHOICE"), out var verifyChoice))
        {
            _verifyChoice = Mathf.Clamp(verifyChoice, 0, 2);
        }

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
        _openingCamera = new Camera3D
        {
            Name = "OpeningCamera",
            Fov = 62f,
            Current = true
        };
        AddChild(_openingCamera);
        _openingCamera.GlobalPosition = new Vector3(5.4f, 5.6f, 13.4f);
        _openingCamera.LookAt(new Vector3(-2.4f, 1.3f, 7.2f), Vector3.Up);

        if (_playerCamera != null)
        {
            _playerCamera.Current = false;
        }
    }

    private void UpdateOpening(float dt)
    {
        _openingElapsed += dt;
        if (_openingCamera == null || _playerCamera == null)
        {
            FinishOpening();
            return;
        }

        var t = Mathf.Clamp(_openingElapsed / OpeningSettleSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        var fromPos = new Vector3(5.4f, 5.6f, 13.4f);
        var toPos = _playerCamera.GlobalPosition;
        _openingCamera.GlobalPosition = fromPos.Lerp(toPos, t);
        var lookFrom = new Vector3(-2.4f, 1.3f, 7.2f);
        var lookTo = _player?.GlobalPosition + new Vector3(0f, 1.4f, -2.5f) ?? lookFrom;
        _openingCamera.LookAt(lookFrom.Lerp(lookTo, t), Vector3.Up);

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

        if (_openingCamera != null)
        {
            _openingCamera.Current = false;
            _openingCamera.QueueFree();
            _openingCamera = null;
        }

        if (_playerCamera != null)
        {
            _playerCamera.Current = true;
        }

        if (_player != null)
        {
            FaceToward(_player, new Vector3(0f, 0.1f, -12f));
        }

        _hud?.HideOpeningBeat();
        SpawnCast();
        _phase = Phase.Intro;
        _lines =
        [
            "Three Gilded Syndicate ruffians step out of the fog, led by Captain Vane.",
            "Hand over the Wayfarer key, friend. You have no idea what you are holding, and I hate ruining a good coat over paperwork."
        ];
        _lineIndex = 0;
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print("The Unbinding: Captain Vane and the Gilded Syndicate corner the captain.");
    }

    private void SpawnCast()
    {
        SpawnFigure("CaptainVane", "Captain Vane", new Vector3(0f, 0f, -11.4f), new Color(0.55f, 0.18f, 0.16f), 1.9f);
        SpawnFigure("ScoutA", "Syndicate Scout", new Vector3(-1.7f, 0f, -10.6f), new Color(0.32f, 0.28f, 0.24f), 1.7f);
        SpawnFigure("ScoutB", "Syndicate Scout", new Vector3(1.7f, 0f, -10.6f), new Color(0.32f, 0.28f, 0.24f), 1.7f);
        SpawnFigure("ScoutC", "Syndicate Scout", new Vector3(0.15f, 0f, -12.3f), new Color(0.28f, 0.26f, 0.22f), 1.65f);
    }

    private void SpawnFigure(string name, string label, Vector3 position, Color color, float height)
    {
        var figure = new Node3D { Name = name, Position = position };
        var material = new StandardMaterial3D
        {
            AlbedoColor = color,
            Roughness = 0.55f,
            Metallic = 0.12f
        };
        figure.AddChild(new MeshInstance3D
        {
            Name = "Body",
            Mesh = new CapsuleMesh { Radius = 0.32f, Height = height },
            MaterialOverride = material,
            Position = new Vector3(0f, height * 0.5f, 0f)
        });
        figure.AddChild(new MeshInstance3D
        {
            Name = "Head",
            Mesh = new SphereMesh { Radius = 0.2f, Height = 0.4f },
            MaterialOverride = material,
            Position = new Vector3(0f, height + 0.08f, 0f)
        });
        figure.AddChild(new Label3D
        {
            Name = "NameLabel",
            Text = label,
            Position = new Vector3(0f, height + 0.45f, 0f),
            FontSize = 26,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(figure);
        if (_player != null)
        {
            FaceToward(figure, _player.GlobalPosition);
        }

        _cast.Add(figure);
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
        _hud?.ShowDialogueLine(speaker, _lines[_lineIndex], "Space  /  Click  /  A     Continue");
        _player?.SetMouseCaptured(false);
    }

    private string ResultSpeaker()
    {
        if (_choice == Scene1Choice.CuriousExplorer && _lineIndex == 1)
        {
            return "Captain Vane";
        }

        if (_choice == Scene1Choice.DashingSwashbuckler && _lineIndex == 0)
        {
            return "Captain";
        }

        if (_choice == Scene1Choice.DashingSwashbuckler && _lineIndex == 1)
        {
            return "Captain Vane";
        }

        if (_choice == Scene1Choice.CuriousExplorer && _lineIndex == 0)
        {
            return "Captain";
        }

        return "Cloud-Port Alley";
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
        ArmConfirmGate();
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
        _hud?.ShowDialogueChoices(
            "Captain",
            "Pick an opening line. Every choice opens the alley gate.",
            [
                "Dashing Swashbuckler  —  Toss the key: “Come take it, Captain.”",
                "Curious Explorer  —  “Wait—you called this a Wayfarer key? What does it open?”",
                "Direct & Pragmatic  —  Kick the dye-cask and bolt."
            ],
            _choiceHighlight);
        _player?.SetMouseCaptured(false);
        ArmConfirmGate();
        GD.Print("The Unbinding: Scene 1 dialogue wheel ready.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        index = Mathf.Clamp(index, 0, 2);
        _choice = (Scene1Choice)index;
        _phase = Phase.Result;
        _lineIndex = 0;
        _lines = ResultLines(_choice.Value);
        ApplyChoiceFlavour(_choice.Value);
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print($"The Unbinding: Scene 1 choice — {_choice}.");
    }

    private static string[] ResultLines(Scene1Choice choice)
    {
        return choice switch
        {
            Scene1Choice.DashingSwashbuckler =>
            [
                "You toss the compass key, catch it, and grin. “Come take it, Captain.”",
                "Vane laughs and orders a chase without drawing heavy weapons. The crew stumbles back.",
                "The alley gate opens toward the catwalks."
            ],
            Scene1Choice.CuriousExplorer =>
            [
                "“Wait—you called this a Wayfarer key? What does it open?”",
                "Vane slips and mentions the derelict ship in Berth Nine. The crew hesitates.",
                "The alley gate opens toward the catwalks."
            ],
            _ =>
            [
                "You kick the dye-cask into the lantern light. Harmless golden smoke fills the alley.",
                "Vane’s crew stumbles back, coughing. You have a clean head start.",
                "The alley gate opens toward the catwalks."
            ]
        };
    }

    private void ApplyChoiceFlavour(Scene1Choice choice)
    {
        switch (choice)
        {
            case Scene1Choice.CuriousExplorer:
                _journalNote = "Journal: The Wayfarer key opens the derelict ship in Berth Nine.";
                _hud?.ShowJournalNote(_journalNote);
                break;
            case Scene1Choice.DirectPragmatic:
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

            var tween = CreateTween();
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
        _hud?.HideDialogue();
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
        _hud?.HideDialogue();
        if (!string.IsNullOrEmpty(_journalNote))
        {
            _hud?.ShowJournalNote(_journalNote);
        }

        _hud?.ShowFeedback("The alley gate is open. Walk through to the catwalks.");
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        var scene2 = GetTree().GetFirstNodeInGroup("scene2") as Scene2Director;
        scene2?.BeginFromAlley();
        GD.Print("The Unbinding: Scene 1 complete. The player can walk through the opened gate.");
        if (_verify
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE2") != "1"
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE3") != "1"
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE4") != "1"
            && OS.GetEnvironment("UNBINDING_VERIFY_SCENE5") != "1")
        {
            _verifyWalking = true;
            _verifyWait = 0.2f;
        }
    }

    private void UpdateVerify(float dt)
    {
        if (_verifyWalking)
        {
            if (_player == null)
            {
                return;
            }

            Input.ActionPress("move_forward");
            if (_player.GlobalPosition.Z <= -15.0f)
            {
                Input.ActionRelease("move_forward");
                var gateOpen = _gate?.IsOpen == true;
                GD.Print(gateOpen
                    ? $"The Unbinding: verify walked onto the catwalk at z={_player.GlobalPosition.Z:0.00}."
                    : "The Unbinding: verify reached the catwalk, but the gate was still closed.");
                GetTree().Quit(gateOpen ? 0 : 1);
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
        _awaitingConfirmRelease = false;
        _confirmCooldown = 0f;

        if (_phase == Phase.Choice)
        {
            Choose(_verifyChoice);
            return;
        }

        HandleConfirm();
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
        _choiceHighlight = vertical < 0f
            ? (_choiceHighlight + 2) % 3
            : (_choiceHighlight + 1) % 3;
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

        // Choice buttons fire on mouse release. A global mouse confirm on press would
        // commit the current highlight before the clicked row is known.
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

    private static void FaceToward(Node3D node, Vector3 target)
    {
        var look = target - node.GlobalPosition;
        look.Y = 0f;
        if (look.LengthSquared() < 0.001f)
        {
            return;
        }

        node.LookAt(node.GlobalPosition + look, Vector3.Up);
    }

    private enum Scene1Choice
    {
        DashingSwashbuckler = 0,
        CuriousExplorer = 1,
        DirectPragmatic = 2
    }
}
