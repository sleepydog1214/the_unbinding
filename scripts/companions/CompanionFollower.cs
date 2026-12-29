using Godot;

namespace TheUnbinding.Companions;

/// <summary>
/// Placeholder companion that trails the player. Swap the mesh later for Bramble, Orin, Vesper, or later crew.
/// </summary>
public partial class CompanionFollower : Node3D
{
    [Export] public NodePath TargetPath { get; set; } = "../Player";
    [Export] public Vector3 FollowOffset { get; set; } = new(-2.1f, 0f, 0.4f);
    [Export] public float FollowSpeed { get; set; } = 6.5f;
    [Export] public float StopDistance { get; set; } = 0.35f;
    [Export] public string CompanionName { get; set; } = "Companion Slot";
    [Export] public string FollowGroup { get; set; } = "companion";

    private Node3D? _target;

    public override void _Ready()
    {
        AddToGroup(string.IsNullOrWhiteSpace(FollowGroup) ? "companion" : FollowGroup);
        if (!TargetPath.IsEmpty)
        {
            _target = GetNodeOrNull<Node3D>(TargetPath);
        }

        _target ??= GetTree().GetFirstNodeInGroup("player") as Node3D;
    }

    public void BecomeBramble()
    {
        CompanionName = "Bramble";
        FollowOffset = new Vector3(-1.55f, 0f, 0.55f);
        var porcelain = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.93f, 0.9f, 0.84f),
            Metallic = 0.18f,
            Roughness = 0.32f
        };
        var brass = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.78f, 0.6f, 0.26f),
            Metallic = 0.72f,
            Roughness = 0.28f
        };

        ReplaceMesh("BodyMesh", new CapsuleMesh { Radius = 0.3f, Height = 2.15f }, porcelain, new Vector3(0f, 1.08f, 0f));
        ReplaceMesh("HeadMesh", new SphereMesh { Radius = 0.22f, Height = 0.44f }, porcelain, new Vector3(0f, 2.22f, 0f));
        if (GetNodeOrNull<MeshInstance3D>("LapelMesh") == null)
        {
            AddChild(new MeshInstance3D
            {
                Name = "LapelMesh",
                Mesh = new BoxMesh { Size = new Vector3(0.42f, 0.18f, 0.12f) },
                MaterialOverride = brass,
                Position = new Vector3(0f, 1.62f, -0.22f)
            });
        }

        var label = GetNodeOrNull<Label3D>("NameLabel");
        if (label != null)
        {
            label.Text = "Bramble";
            label.Position = new Vector3(0f, 2.58f, 0f);
        }

        GD.Print("The Unbinding: companion slot is now Bramble.");
    }

    public void BecomeOrin()
    {
        CompanionName = "Orin";
        FollowOffset = new Vector3(1.7f, 0f, 0.65f);
        FollowSpeed = 6.2f;
        var robe = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.18f, 0.22f, 0.34f),
            Metallic = 0.08f,
            Roughness = 0.62f
        };
        var ink = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.72f, 0.78f, 0.86f),
            Metallic = 0.12f,
            Roughness = 0.4f
        };
        var brass = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.78f, 0.6f, 0.26f),
            Metallic = 0.72f,
            Roughness = 0.28f
        };

        ReplaceMesh("BodyMesh", new CapsuleMesh { Radius = 0.28f, Height = 1.95f }, robe, new Vector3(0f, 0.98f, 0f));
        ReplaceMesh("HeadMesh", new SphereMesh { Radius = 0.2f, Height = 0.4f }, ink, new Vector3(0f, 2.05f, 0f));
        if (GetNodeOrNull<MeshInstance3D>("FolioMesh") == null)
        {
            AddChild(new MeshInstance3D
            {
                Name = "FolioMesh",
                Mesh = new BoxMesh { Size = new Vector3(0.28f, 0.36f, 0.08f) },
                MaterialOverride = brass,
                Position = new Vector3(0.28f, 1.18f, -0.18f)
            });
        }

        var label = GetNodeOrNull<Label3D>("NameLabel");
        if (label != null)
        {
            label.Text = "Orin";
            label.Position = new Vector3(0f, 2.42f, 0f);
        }

        GD.Print("The Unbinding: companion slot is now Orin.");
    }

    public void BecomeVesper()
    {
        CompanionName = "Vesper";
        // Walks behind, in the gap between Bramble and the captain, so the captain stays visible to the camera.
        FollowOffset = new Vector3(-0.6f, 0f, 1.2f);
        FollowSpeed = 6.6f;
        var coat = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.52f, 0.16f, 0.2f),
            Metallic = 0.12f,
            Roughness = 0.48f
        };
        var dusk = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.86f, 0.74f, 0.62f),
            Metallic = 0.08f,
            Roughness = 0.42f
        };
        var steel = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.72f, 0.76f, 0.8f),
            Metallic = 0.78f,
            Roughness = 0.22f
        };

        ReplaceMesh("BodyMesh", new CapsuleMesh { Radius = 0.27f, Height = 1.92f }, coat, new Vector3(0f, 0.96f, 0f));
        ReplaceMesh("HeadMesh", new SphereMesh { Radius = 0.2f, Height = 0.4f }, dusk, new Vector3(0f, 2.04f, 0f));
        if (GetNodeOrNull<MeshInstance3D>("BladeMesh") == null)
        {
            AddChild(new MeshInstance3D
            {
                Name = "BladeMesh",
                Mesh = new BoxMesh { Size = new Vector3(0.08f, 0.92f, 0.04f) },
                MaterialOverride = steel,
                Position = new Vector3(0.32f, 1.12f, -0.08f),
                RotationDegrees = new Vector3(12f, 0f, 18f)
            });
        }

        var label = GetNodeOrNull<Label3D>("NameLabel");
        if (label != null)
        {
            label.Text = "Vesper";
            label.Position = new Vector3(0f, 2.4f, 0f);
        }

        GD.Print("The Unbinding: companion slot is now Vesper.");
    }

    [Export] public bool FollowEnabled { get; set; } = true;

    public void SnapToTarget()
    {
        if (_target == null)
        {
            return;
        }

        var desired = _target.GlobalTransform * FollowOffset;
        desired.Y = _target.GlobalPosition.Y;
        GlobalPosition = desired;
        FaceTarget();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_target == null || !FollowEnabled)
        {
            return;
        }

        var desired = _target.GlobalTransform * FollowOffset;
        desired.Y = _target.GlobalPosition.Y;

        var toTarget = desired - GlobalPosition;
        toTarget.Y = 0f;
        if (toTarget.Length() <= StopDistance)
        {
            FaceTarget();
            return;
        }

        var step = Mathf.Min(1f, FollowSpeed * (float)delta);
        GlobalPosition = GlobalPosition.Lerp(desired, step);
        FaceTarget();
    }

    private void ReplaceMesh(string name, Mesh mesh, Material material, Vector3 position)
    {
        var instance = GetNodeOrNull<MeshInstance3D>(name);
        if (instance == null)
        {
            instance = new MeshInstance3D { Name = name };
            AddChild(instance);
        }

        if (instance.Mesh is { } currentMesh)
        {
            for (var surface = 0; surface < currentMesh.GetSurfaceCount(); surface++)
            {
                instance.SetSurfaceOverrideMaterial(surface, null);
            }
        }

        instance.Mesh = mesh;
        instance.MaterialOverride = material;
        instance.Position = position;
    }

    private void FaceTarget()
    {
        if (_target == null)
        {
            return;
        }

        var look = _target.GlobalPosition - GlobalPosition;
        look.Y = 0f;
        if (look.LengthSquared() < 0.001f)
        {
            return;
        }

        LookAt(GlobalPosition + look, Vector3.Up);
    }
}
