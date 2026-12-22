using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Root of the Chapter 1 greybox scene. Keeps a spawn point for later companion and dialogue work.
/// </summary>
public partial class SkyPortGreybox : Node3D
{
    public override void _Ready()
    {
        GD.Print("The Unbinding — Chapter 1 greybox: Sky-Port Escape");
    }
}
