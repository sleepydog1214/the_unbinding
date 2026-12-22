using Godot;

namespace TheUnbinding.Ui;

public partial class HudController : CanvasLayer
{
    public override void _Ready()
    {
        var hint = GetNodeOrNull<Label>("%HintLabel");
        if (hint != null)
        {
            hint.Text = "WASD move   Mouse look   Shift sprint   Space jump   Esc free cursor";
        }
    }
}
