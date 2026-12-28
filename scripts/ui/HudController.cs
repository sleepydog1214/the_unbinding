using Godot;

namespace TheUnbinding.Ui;

public partial class HudController : CanvasLayer
{
    private const string HintText =
        "WASD move   Mouse / right stick look   Shift or L1 sprint toggle   Space jump   E or X interact   Space / click / A confirm   Esc free cursor";

    /// <summary>Shown in the banner. Each chapter scene sets its own.</summary>
    [Export] public string ChapterTitle { get; set; } = "Chapter 1 Greybox";

    private Label? _hint;
    private Label? _sprint;
    private Control? _promptRoot;
    private Label? _prompt;
    private Label? _feedback;
    private Control? _openingRoot;
    private Label? _openingLine;
    private Label? _openingSkip;
    private Control? _dialogueRoot;
    private Label? _speaker;
    private Label? _line;
    private Label? _continueHint;
    private Control? _choiceRoot;
    private readonly Button[] _choices = new Button[3];
    private Label? _journal;
    private float _feedbackRemaining;
    private int _choiceHighlight;

    [Signal]
    public delegate void DialogueChoicePressedEventHandler(int index);

    public override void _Ready()
    {
        AddToGroup("hud");
        _hint = GetNodeOrNull<Label>("%HintLabel");
        _sprint = GetNodeOrNull<Label>("%SprintLabel");
        _promptRoot = GetNodeOrNull<Control>("%InteractPrompt");
        _prompt = GetNodeOrNull<Label>("%InteractPromptLabel");
        _feedback = GetNodeOrNull<Label>("%FeedbackLabel");
        _openingRoot = GetNodeOrNull<Control>("%OpeningBeat");
        _openingLine = GetNodeOrNull<Label>("%OpeningLine");
        _openingSkip = GetNodeOrNull<Label>("%OpeningSkip");
        _dialogueRoot = GetNodeOrNull<Control>("%DialogueRoot");
        _speaker = GetNodeOrNull<Label>("%DialogueSpeaker");
        _line = GetNodeOrNull<Label>("%DialogueLine");
        _continueHint = GetNodeOrNull<Label>("%DialogueContinue");
        _choiceRoot = GetNodeOrNull<Control>("%DialogueChoices");
        _choices[0] = GetNodeOrNull<Button>("%Choice0")!;
        _choices[1] = GetNodeOrNull<Button>("%Choice1")!;
        _choices[2] = GetNodeOrNull<Button>("%Choice2")!;
        _journal = GetNodeOrNull<Label>("%JournalNote");

        var title = GetNodeOrNull<Label>("Margin/VBox/TitleLabel");
        if (title != null)
        {
            title.Text = $"The Unbinding  ·  {ChapterTitle}";
        }

        if (_hint != null)
        {
            _hint.Text = HintText;
        }

        for (var i = 0; i < _choices.Length; i++)
        {
            var index = i;
            if (_choices[i] != null)
            {
                _choices[i].Pressed += () => EmitSignal(SignalName.DialogueChoicePressed, index);
            }
        }

        SetSprinting(false);
        HideInteractPrompt();
        HideOpeningBeat();
        HideDialogue();
        if (_feedback != null)
        {
            _feedback.Visible = false;
        }

        if (_journal != null)
        {
            _journal.Visible = false;
        }
    }

    public void SetControlHint(string text)
    {
        if (_hint != null)
        {
            _hint.Text = text;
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

    public void ShowFeedback(string text, float seconds = 4f)
    {
        if (_feedback == null)
        {
            return;
        }

        _feedback.Text = text;
        _feedback.Visible = true;
        _feedbackRemaining = Mathf.Max(1.5f, seconds);
        GD.Print($"The Unbinding HUD: {text}");
    }

    public void ShowOpeningBeat(string line, string skipHint)
    {
        if (_openingRoot == null)
        {
            return;
        }

        if (_openingLine != null)
        {
            _openingLine.Text = line;
        }

        if (_openingSkip != null)
        {
            _openingSkip.Text = skipHint;
        }

        _openingRoot.Visible = true;
        HideDialogue();
    }

    public void HideOpeningBeat()
    {
        if (_openingRoot != null)
        {
            _openingRoot.Visible = false;
        }
    }

    public void ShowDialogueLine(string speaker, string line, string continueHint)
    {
        if (_dialogueRoot == null)
        {
            return;
        }

        HideOpeningBeat();
        _dialogueRoot.Visible = true;
        if (_speaker != null)
        {
            _speaker.Text = speaker;
        }

        if (_line != null)
        {
            _line.Text = line;
        }

        if (_continueHint != null)
        {
            _continueHint.Text = continueHint;
            _continueHint.Visible = true;
        }

        if (_choiceRoot != null)
        {
            _choiceRoot.Visible = false;
        }
    }

    public void ShowDialogueChoices(string speaker, string prompt, string[] choices, int highlight)
    {
        if (_dialogueRoot == null)
        {
            return;
        }

        HideOpeningBeat();
        _dialogueRoot.Visible = true;
        if (_speaker != null)
        {
            _speaker.Text = speaker;
        }

        if (_line != null)
        {
            _line.Text = prompt;
        }

        if (_continueHint != null)
        {
            _continueHint.Text = "Click a line, or move the highlight and confirm with Space / A";
            _continueHint.Visible = true;
        }

        if (_choiceRoot != null)
        {
            _choiceRoot.Visible = true;
        }

        for (var i = 0; i < _choices.Length; i++)
        {
            if (_choices[i] == null)
            {
                continue;
            }

            _choices[i].Text = i < choices.Length ? choices[i] : string.Empty;
            _choices[i].Visible = i < choices.Length;
        }

        SetDialogueChoiceHighlight(highlight);
    }

    public void SetDialogueChoiceHighlight(int highlight)
    {
        _choiceHighlight = Mathf.Clamp(highlight, 0, _choices.Length - 1);
        for (var i = 0; i < _choices.Length; i++)
        {
            if (_choices[i] == null)
            {
                continue;
            }

            var selected = i == _choiceHighlight;
            _choices[i].Modulate = selected
                ? new Color(1f, 0.94f, 0.72f)
                : new Color(0.86f, 0.86f, 0.84f);
        }
    }

    public void HideDialogue()
    {
        if (_dialogueRoot != null)
        {
            _dialogueRoot.Visible = false;
        }

        if (_choiceRoot != null)
        {
            _choiceRoot.Visible = false;
        }
    }

    public void ShowJournalNote(string text)
    {
        if (_journal == null)
        {
            return;
        }

        _journal.Text = text;
        _journal.Visible = true;
        GD.Print($"The Unbinding HUD: {text}");
    }
}
