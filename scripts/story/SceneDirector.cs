using System;
using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Shared plumbing for every scene director: the captain, HUD, and companion lookups,
/// single-press confirm, dialogue-wheel input, cutscene cameras, and greybox figures.
/// Story beats and phases stay in the individual directors.
/// </summary>
public abstract partial class SceneDirector : Node3D
{
    protected const string ContinueHint = "Space  /  Click  /  A     Continue";
    protected const string SkipHint = "Space  /  Click  /  A     Skip";

    private readonly ConfirmGate _confirmGate = new();
    private Camera3D? _cutsceneCamera;
    private bool _navHeld;
    private bool _choicesBound;
    private string? _pendingFeedback;
    private float _pendingFeedbackSeconds;

    protected PlayerController? Captain { get; private set; }
    protected HudController? Hud { get; private set; }
    protected CompanionFollower? Companion { get; private set; }
    protected Camera3D? CaptainCamera { get; private set; }
    protected Camera3D? CutsceneCamera => _cutsceneCamera;

    /// <summary>Name of the sibling greybox level node that owns this chapter's set pieces.</summary>
    protected abstract string LevelName { get; }

    protected void BindCast()
    {
        Captain = FirstInGroup<PlayerController>("player");
        Hud = FirstInGroup<HudController>("hud");
        Companion = FirstInGroup<CompanionFollower>("companion");
        CaptainCamera = Captain?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");
    }

    protected T? FirstInGroup<T>(string group) where T : class
    {
        return GetTree().GetFirstNodeInGroup(group) as T;
    }

    protected T? LevelNode<T>(string path) where T : class
    {
        return GetNodeOrNull<T>($"../{LevelName}/{path}");
    }

    // Confirm and dialogue wheel

    protected void TickConfirm(float dt)
    {
        _confirmGate.Tick(dt);
    }

    protected void ArmConfirm()
    {
        _confirmGate.Arm();
    }

    /// <summary>Verify playback skips the human release wait.</summary>
    protected void ForceConfirmReady()
    {
        _confirmGate.ForceReady();
    }

    /// <summary>
    /// True once per confirm press. Pass <paramref name="choosing"/> while the dialogue wheel is up:
    /// choice buttons fire on mouse release, so a mouse press must not commit the current
    /// highlight before the clicked row is known.
    /// </summary>
    protected bool WantsConfirm(bool choosing = false)
    {
        var held = Input.IsActionPressed("confirm") || Input.IsActionPressed("interact");
        var justPressed = Input.IsActionJustPressed("confirm") || Input.IsActionJustPressed("interact");
        return _confirmGate.TryConsume(held, justPressed) && !(choosing && MouseConfirmOnly());
    }

    protected void BindChoices(HudController.DialogueChoicePressedEventHandler choose)
    {
        if (Hud == null || _choicesBound)
        {
            return;
        }

        Hud.DialogueChoicePressed += choose;
        _choicesBound = true;
    }

    /// <summary>Steps the wheel highlight once per stick or key push.</summary>
    protected void UpdateChoiceHighlight(ref int highlight, int count)
    {
        var move = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var look = Input.GetVector("look_left", "look_right", "look_up", "look_down");
        var vertical = ChoiceNavigation.DominantVertical(move.Y, look.Y);
        if (!ChoiceNavigation.AxisEngaged(vertical))
        {
            _navHeld = false;
            return;
        }

        if (_navHeld)
        {
            return;
        }

        _navHeld = true;
        highlight = ChoiceNavigation.Step(highlight, count, vertical);
        Hud?.SetDialogueChoiceHighlight(highlight);
    }

    /// <summary>Reads a number-row or keypad press as a zero-based choice below <paramref name="count"/>.</summary>
    protected static bool TryReadChoiceKey(InputEvent @event, int count, out int index)
    {
        index = -1;
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return false;
        }

        index = key.PhysicalKeycode switch
        {
            Key.Key1 or Key.Kp1 => 0,
            Key.Key2 or Key.Kp2 => 1,
            Key.Key3 or Key.Kp3 => 2,
            _ => -1
        };
        return index >= 0 && index < count;
    }

    private static bool MouseConfirmOnly()
    {
        return Input.IsMouseButtonPressed(MouseButton.Left)
            && !Input.IsPhysicalKeyPressed(Key.Space)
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

    // Feedback that must land after the interact prompt has written its own line

    protected void QueueFeedback(string text, float seconds)
    {
        _pendingFeedback = text;
        _pendingFeedbackSeconds = seconds;
    }

    protected void FlushPendingFeedback()
    {
        if (string.IsNullOrEmpty(_pendingFeedback))
        {
            return;
        }

        Hud?.ShowFeedback(_pendingFeedback, _pendingFeedbackSeconds);
        _pendingFeedback = null;
    }

    // Cutscene camera

    protected void StartCutsceneCamera(string name, float fov, Vector3 position, Vector3 lookAt)
    {
        EndCutsceneCamera();
        _cutsceneCamera = new Camera3D { Name = name, Fov = fov, Current = true };
        AddChild(_cutsceneCamera);
        _cutsceneCamera.GlobalPosition = position;
        _cutsceneCamera.LookAt(lookAt, Vector3.Up);
        if (CaptainCamera != null)
        {
            CaptainCamera.Current = false;
        }
    }

    /// <summary>Hands the view back to the captain. Safe to call when no cutscene is running.</summary>
    protected void EndCutsceneCamera()
    {
        if (_cutsceneCamera == null)
        {
            return;
        }

        _cutsceneCamera.Current = false;
        _cutsceneCamera.QueueFree();
        _cutsceneCamera = null;
        if (CaptainCamera != null)
        {
            CaptainCamera.Current = true;
        }
    }

    // Set pieces

    protected static void Rebind(StoryInteractable? interactable, Action<StoryInteractable> handler)
    {
        if (interactable == null)
        {
            return;
        }

        interactable.Activated -= handler;
        interactable.Activated += handler;
    }

    protected static void SetStoryEnabled(StoryInteractable? interactable, bool enabled)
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

    protected static void DisableBody(StaticBody3D? body)
    {
        if (body == null)
        {
            return;
        }

        body.CollisionLayer = 0;
        body.CollisionMask = 0;
        foreach (var child in body.GetChildren())
        {
            if (child is CollisionShape3D shape)
            {
                shape.Disabled = true;
            }
        }
    }

    protected Node3D SpawnFigure(string name, string label, Vector3 position, Color color, float height, float radius = 0.32f)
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
            Mesh = new CapsuleMesh { Radius = radius, Height = height },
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
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(figure);
        return figure;
    }

    protected static void FaceToward(Node3D node, Vector3 target)
    {
        var look = target - node.GlobalPosition;
        look.Y = 0f;
        if (look.LengthSquared() < 0.001f)
        {
            return;
        }

        node.LookAt(node.GlobalPosition + look, Vector3.Up);
    }

    protected static void ReleaseMove()
    {
        Input.ActionRelease("move_forward");
        Input.ActionRelease("move_back");
        Input.ActionRelease("move_left");
        Input.ActionRelease("move_right");
    }
}
