using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Harmless greybox interactable used to test the prompt and interact action.
/// The practice plaque does not start Chapter 1 story beats. Scene 1 runs on its own.
/// </summary>
public partial class GreyboxInteractable : Node3D
{
    [Export] public string Prompt { get; set; } = "Inspect plaque";
    [Export] public string Feedback { get; set; } = "The plaque is blank. Nothing else happens.";
    [Export] public float InteractRange { get; set; } = 4.5f;

    private StandardMaterial3D? _material;
    private Color _idleColor = new(0.55f, 0.56f, 0.58f);
    private Color _activeColor = new(0.78f, 0.8f, 0.84f);
    private float _flashRemaining;

    public override void _Ready()
    {
        AddToGroup("interactable");
        var mesh = GetNodeOrNull<MeshInstance3D>("Mesh")
            ?? FindChild("Mesh", recursive: true, owned: false) as MeshInstance3D;
        _material = mesh?.MaterialOverride as StandardMaterial3D
            ?? mesh?.GetActiveMaterial(0) as StandardMaterial3D;
        if (_material != null)
        {
            _idleColor = _material.AlbedoColor;
        }
    }

    public override void _Process(double delta)
    {
        if (_flashRemaining <= 0f || _material == null)
        {
            return;
        }

        _flashRemaining -= (float)delta;
        if (_flashRemaining <= 0f)
        {
            _material.AlbedoColor = _idleColor;
        }
    }

    public virtual bool CanUse => true;

    public virtual string Interact()
    {
        if (_material != null)
        {
            _material.AlbedoColor = _activeColor;
            _flashRemaining = 1.6f;
        }

        GD.Print($"The Unbinding: interacted with {Name}. {Feedback}");
        return Feedback;
    }
}
