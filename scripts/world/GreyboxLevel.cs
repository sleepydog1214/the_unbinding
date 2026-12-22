using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Builds a modest Chapter 1 greybox: Cloud-Port Alley, a short catwalk, and a Berth Nine pad.
/// Geometry is placeholder so later art can replace it without changing the play space.
/// </summary>
public partial class GreyboxLevel : Node3D
{
    public override void _Ready()
    {
        BuildSkyPort();
    }

    private void BuildSkyPort()
    {
        var stone = MakeMaterial(new Color(0.42f, 0.38f, 0.34f));
        var timber = MakeMaterial(new Color(0.45f, 0.30f, 0.18f));
        var brass = MakeMaterial(new Color(0.72f, 0.55f, 0.24f), 0.35f);
        var lantern = MakeMaterial(new Color(1f, 0.82f, 0.42f), 0.1f, new Color(1f, 0.72f, 0.28f));
        var cloth = MakeMaterial(new Color(0.55f, 0.22f, 0.20f));
        var hull = MakeMaterial(new Color(0.62f, 0.48f, 0.28f), 0.4f);
        var rail = MakeMaterial(new Color(0.28f, 0.24f, 0.20f));

        // Cloud-Port Alley floor and walls.
        AddBox("AlleyFloor", new Vector3(0f, -0.25f, 0f), new Vector3(10f, 0.5f, 28f), stone);
        AddBox("AlleyWallLeft", new Vector3(-5.25f, 2f, 0f), new Vector3(0.5f, 4.5f, 28f), stone);
        AddBox("AlleyWallRight", new Vector3(5.25f, 2f, 0f), new Vector3(0.5f, 4.5f, 28f), stone);
        AddBox("AlleyBackWall", new Vector3(0f, 2f, 14.25f), new Vector3(11f, 4.5f, 0.5f), stone);

        // Relic stall and dye cask from Scene 1.
        AddBox("RelicStall", new Vector3(-3.2f, 0.7f, 7.5f), new Vector3(2.4f, 1.4f, 1.6f), timber);
        AddBox("StallAwning", new Vector3(-3.2f, 1.7f, 7.5f), new Vector3(2.8f, 0.12f, 2.0f), cloth);
        AddCylinder("DyeCask", new Vector3(3.1f, 0.55f, 6.2f), 0.45f, 1.1f, brass);

        AddLantern("LanternA", new Vector3(-4.4f, 3.2f, 8f), lantern);
        AddLantern("LanternB", new Vector3(4.4f, 3.2f, 4f), lantern);
        AddLantern("LanternC", new Vector3(-4.4f, 3.2f, -2f), lantern);
        AddLantern("LanternD", new Vector3(4.4f, 3.2f, -8f), lantern);

        // Archway toward the catwalks. The gate starts closed until Scene 1 resolves.
        AddBox("ArchLeft", new Vector3(-2.4f, 2.1f, -13.6f), new Vector3(0.7f, 4.2f, 0.7f), brass);
        AddBox("ArchRight", new Vector3(2.4f, 2.1f, -13.6f), new Vector3(0.7f, 4.2f, 0.7f), brass);
        AddBox("ArchTop", new Vector3(0f, 4.3f, -13.6f), new Vector3(5.5f, 0.5f, 0.7f), brass);
        AddAlleyGate(brass);
        AddCompassKey();

        // Scene 2 catwalk with forgiving rails.
        AddBox("Catwalk", new Vector3(0f, -0.15f, -24f), new Vector3(3.2f, 0.3f, 20f), timber);
        AddBox("CatwalkRailLeft", new Vector3(-1.7f, 0.7f, -24f), new Vector3(0.18f, 1.4f, 20f), rail);
        AddBox("CatwalkRailRight", new Vector3(1.7f, 0.7f, -24f), new Vector3(0.18f, 1.4f, 20f), rail);
        AddBox("Crate", new Vector3(0.6f, 0.4f, -20f), new Vector3(1.1f, 0.8f, 1.1f), timber);

        // Berth Nine pad and a placeholder Lantern hull.
        AddBox("BerthNine", new Vector3(0f, -0.2f, -38f), new Vector3(14f, 0.4f, 10f), stone);
        AddBox("LanternHull", new Vector3(0f, 1.3f, -39.5f), new Vector3(3.2f, 2.2f, 7.5f), hull);
        AddBox("LanternCabin", new Vector3(0f, 2.7f, -38.2f), new Vector3(2.2f, 1.2f, 3.2f), brass);
        AddCylinder("MooringLockA", new Vector3(-3.4f, 0.6f, -36.2f), 0.4f, 1.2f, brass);
        AddCylinder("MooringLockB", new Vector3(3.4f, 0.6f, -36.2f), 0.4f, 1.2f, brass);
        AddCylinder("MooringLockC", new Vector3(0f, 0.6f, -42.4f), 0.4f, 1.2f, brass);

        AddLabel("LabelAlley", "Scene 1  Cloud-Port Alley", new Vector3(0f, 3.6f, 12.2f));
        AddLabel("LabelCatwalk", "Scene 2  Swaying Catwalks", new Vector3(0f, 2.8f, -16f));
        AddLabel("LabelBerth", "Scene 3  Berth Nine / The Lantern", new Vector3(0f, 4.4f, -34.5f));

        // Harmless test interactable near spawn so the prompt can be checked without story beats.
        AddPracticePlaque(new Vector3(2.3f, 0f, 8.1f));
    }

    private void AddAlleyGate(Material material)
    {
        var gate = new AlleyGate
        {
            Name = "AlleyGate",
            Position = new Vector3(0f, 0f, -13.55f)
        };
        var body = new StaticBody3D { Name = "Body" };
        var size = new Vector3(4.1f, 3.3f, 0.22f);
        body.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material,
            Position = new Vector3(0f, 1.65f, 0f)
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = new Vector3(0f, 1.65f, 0f)
        });
        gate.AddChild(body);
        gate.AddChild(new Label3D
        {
            Name = "GateLabel",
            Text = "Alley gate",
            Position = new Vector3(0f, 3.55f, 0.2f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(gate);
    }

    private void AddCompassKey()
    {
        var key = new Node3D
        {
            Name = "CompassKey",
            Position = new Vector3(-3.2f, 1.52f, 7.5f)
        };
        var glow = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.86f, 0.68f, 0.28f),
            Metallic = 0.7f,
            Roughness = 0.28f,
            EmissionEnabled = true,
            Emission = new Color(1f, 0.82f, 0.35f),
            EmissionEnergyMultiplier = 1.8f
        };
        key.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = new Vector3(0.18f, 0.08f, 0.42f) },
            MaterialOverride = glow
        });
        key.AddChild(new Label3D
        {
            Name = "KeyLabel",
            Text = "Compass key",
            Position = new Vector3(0f, 0.38f, 0f),
            FontSize = 22,
            PixelSize = 0.005f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.9f, 0.55f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(key);
    }

    private void AddPracticePlaque(Vector3 position)
    {
        var plaque = new GreyboxInteractable
        {
            Name = "PracticePlaque",
            Position = position,
            Prompt = "Inspect plaque",
            Feedback = "The plaque is blank. Nothing else happens.",
            InteractRange = 4.5f
        };

        var material = MakeMaterial(new Color(0.55f, 0.56f, 0.58f), 0.08f);
        var body = new StaticBody3D { Name = "Body" };
        var mesh = new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = new Vector3(0.7f, 1.15f, 0.18f) },
            MaterialOverride = material,
            Position = new Vector3(0f, 0.7f, 0f)
        };
        var collision = new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = new Vector3(0.7f, 1.15f, 0.18f) },
            Position = new Vector3(0f, 0.7f, 0f)
        };
        body.AddChild(mesh);
        body.AddChild(collision);
        plaque.AddChild(body);

        var label = new Label3D
        {
            Name = "PlaqueLabel",
            Text = "Practice plaque",
            Position = new Vector3(0f, 1.55f, 0f),
            FontSize = 26,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(0.92f, 0.93f, 0.95f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        };
        plaque.AddChild(label);
        AddChild(plaque);
    }

    private static StandardMaterial3D MakeMaterial(Color albedo, float metallic = 0.05f, Color? emission = null)
    {
        var material = new StandardMaterial3D
        {
            AlbedoColor = albedo,
            Metallic = metallic,
            Roughness = 0.7f
        };

        if (emission.HasValue)
        {
            material.EmissionEnabled = true;
            material.Emission = emission.Value;
            material.EmissionEnergyMultiplier = 2.2f;
        }

        return material;
    }

    private void AddBox(string name, Vector3 position, Vector3 size, Material material)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        var mesh = new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material
        };
        var collision = new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size }
        };
        body.AddChild(mesh);
        body.AddChild(collision);
        AddChild(body);
    }

    private void AddCylinder(string name, Vector3 position, float radius, float height, Material material)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        var mesh = new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = radius, BottomRadius = radius, Height = height },
            MaterialOverride = material
        };
        var collision = new CollisionShape3D
        {
            Shape = new CylinderShape3D { Radius = radius, Height = height }
        };
        body.AddChild(mesh);
        body.AddChild(collision);
        AddChild(body);
    }

    private void AddLantern(string name, Vector3 position, Material material)
    {
        AddCylinder(name, position, 0.18f, 0.45f, material);
        var light = new OmniLight3D
        {
            Name = name + "Light",
            Position = position,
            LightColor = new Color(1f, 0.78f, 0.42f),
            LightEnergy = 2.4f,
            OmniRange = 7.5f
        };
        AddChild(light);
    }

    private void AddLabel(string name, string text, Vector3 position)
    {
        var label = new Label3D
        {
            Name = name,
            Text = text,
            Position = position,
            FontSize = 28,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        };
        AddChild(label);
    }
}
