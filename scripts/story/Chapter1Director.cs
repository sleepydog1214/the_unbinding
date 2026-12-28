using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Base for the Chapter 1 scene directors. Adds the shared chapter state held by the scene root.
/// </summary>
public abstract partial class Chapter1Director : SceneDirector
{
    private Chapter1State? _story;

    protected override string LevelName => "GreyboxLevel";

    protected Chapter1State Story => _story ??= GetParent<SkyPortGreybox>().Story;
}
