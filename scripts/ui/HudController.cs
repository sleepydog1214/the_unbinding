using Godot;

namespace TheUnbinding.Ui;

public partial class HudController : CanvasLayer
{
    private const string HintText =
        "WASD move   Mouse / right stick look   Shift or L1 sprint toggle   Space jump   E or X interact   Esc free cursor";

    private Label? _hint;
    private Label? _sprint;
    private Control? _promptRoot;
    private Label? _prompt;
    private Label? _feedback;
    private float _feedbackRemaining;

    public override void _Ready()
    {
        AddToGroup("hud");
        _hint = GetNodeOrNull<Label>("%HintLabel");
        _sprint = GetNodeOrNull<Label>("%SprintLabel");
        _promptRoot = GetNodeOrNull<Control>("%InteractPrompt");
        _prompt = GetNodeOrNull<Label>("%InteractPromptLabel");
        _feedback = GetNodeOrNull<Label>("%FeedbackLabel");

        if (_hint != null)
        {
            _hint.Text = HintText;
        }

        SetSprinting(false);
        HideInteractPrompt();
        if (_feedback != null)
        {
            _feedback.Visible = false;
        }
    }

    public override void _Process(double delta)
    {
        if (_feedbackRemaining <= 0f || _feedback == null)
        {
            return;
        }

        _feedbackRemaining -= (float)delta;
        if (_feedbackRemaining <= 0f)
        {
            _feedback.Visible = false;
        }
    }

    public void SetSprinting(bool sprinting)
    {
        if (_sprint == null)
        {
            return;
        }

        _sprint.Text = sprinting ? "Sprinting  ·  press Shift or L1 to walk" : "Walking  ·  press Shift or L1 to sprint";
    }

    public void ShowInteractPrompt(string actionText)
    {
        if (_promptRoot == null || _prompt == null)
        {
            return;
        }

        _prompt.Text = $"E  /  X     {actionText}";
        _promptRoot.Visible = true;
    }

    public void HideInteractPrompt()
    {
        if (_promptRoot != null)
        {
            _promptRoot.Visible = false;
        }
    }

    public void ShowFeedback(string text)
    {
        if (_feedback == null)
        {
            return;
        }

        _feedback.Text = text;
        _feedback.Visible = true;
        _feedbackRemaining = 4f;
        GD.Print($"The Unbinding HUD: {text}");
    }
}
