using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 5 greybox: a safe foundry, an old-network ledger, and its quiet mechanism.
/// </summary>
public partial class ClockworkFoundryLevel : Node3D
{
    public override void _Ready()
    {
        BuildFoundry();
    }

    private void BuildFoundry()
    {
        var floor = MakeMaterial(new Color(0.25f, 0.24f, 0.2f));
        var walkway = MakeMaterial(new Color(0.48f, 0.37f, 0.22f), 0.35f);
        var brass = MakeMaterial(new Color(0.72f, 0.5f, 0.22f), 0.58f);
        var iron = MakeMaterial(new Color(0.24f, 0.29f, 0.3f), 0.72f);
        var steam = MakeMaterial(new Color(0.72f, 0.82f, 0.82f, 0.66f), 0.02f);
        var glow = MakeMaterial(new Color(0.36f, 0.78f, 0.68f), 0.12f, new Color(0.24f, 0.82f, 0.66f));

        AddBox("FoundryFloor", new Vector3(0f, -0.25f, -7f), new Vector3(34f, 0.5f, 36f), floor);
        AddBox("BrassWalkway", new Vector3(0f, 0.02f, -6.4f), new Vector3(5.4f, 0.12f, 27f), walkway);
        AddBox("ArrivalPlatform", new Vector3(0f, 0.08f, 8.5f), new Vector3(10f, 0.16f, 4.5f), walkway);

        BuildPipes(brass, iron, steam);
        BuildFlywheel(brass, iron, glow);

        AddStoryInteractable(
            "NetworkLedger",
            new Vector3(-3.9f, 0f, -3.2f),
            "Read the old-network ledger",
            "The brass ledger records how the old network drew power between realms.",
            brass,
            new Vector3(0.9f, 1.5f, 0.28f));
        AddStoryInteractable(
            "SteamValve",
            new Vector3(0f, 0f, -9.2f),
            Chapter5StoryRules.SteamPrompt,
            "The steam valve waits beside the quiet return pipe.",
            glow,
            new Vector3(1.05f, 1.5f, 0.85f));
        AddStoryInteractable(
            "FlywheelRelease",
            new Vector3(0f, 0f, -15.8f),
            Chapter5StoryRules.FlywheelPrompt,
            "The flywheel rests behind a brass release lever.",
            brass,
            new Vector3(1.1f, 1.6f, 0.5f));
        AddStoryInteractable(
            "OrinFoundryHint",
            new Vector3(4.5f, 0f, -5.7f),
            "Ask Orin for a foundry hint",
            "Orin can offer a gentle hint about the foundry sequence.",
            iron,
            new Vector3(0.7f, 1.25f, 0.24f));
        AddStoryInteractable(
            "MirrorCoastHeading",
            new Vector3(0f, 0f, -20.6f),
            Chapter5StoryRules.Chapter6HeadingPrompt(false),
            "A new heading has not yet been read.",
            brass,
            new Vector3(1.2f, 1.6f, 0.38f));

        AddLabel("LabelArrival", "Scene 1  Clockwork Foundry Arrival", new Vector3(0f, 4.2f, 9.5f));
        AddLabel("LabelLedger", "Old-network ledger", new Vector3(-3.9f, 2.8f, -3.2f));
        AddLabel("LabelMechanism", "Quiet return pipe  /  flywheel", new Vector3(0f, 5.2f, -14f));
        AddLabel("LabelHeading", "The Mirror Coast heading", new Vector3(0f, 3.2f, -20.6f));
    }

    private void BuildPipes(Material brass, Material iron, Material steam)
    {
        foreach (var x in new[] { -7.5f, 7.5f })
        {
            AddBox($"Support{x}", new Vector3(x, 2.1f, -7f), new Vector3(0.45f, 4.2f, 0.45f), iron);
            AddVisualBox($"UpperPipe{x}", new Vector3(x * 0.5f, 4.4f, -7f), new Vector3(0.4f, 0.4f, 18f), brass);
        }

        AddVisualBox("SteamPipe", new Vector3(2.2f, 1.9f, -9.2f), new Vector3(4.4f, 0.45f, 0.45f), iron);
        AddVisualBox("ReturnPipe", new Vector3(-2.2f, 1.35f, -9.2f), new Vector3(4.4f, 0.35f, 0.35f), brass);
        AddVisualBox("SteamCloud", new Vector3(3.2f, 2.35f, -9.2f), new Vector3(1.3f, 1.25f, 1.3f), steam);
        AddVisualBox("FoundryBeam", new Vector3(0f, 5.1f, -7f), new Vector3(16f, 0.45f, 0.45f), iron);
    }

    private void BuildFlywheel(Material brass, Material iron, Material glow)
    {
        AddVisualBox("FlywheelAxle", new Vector3(0f, 2.2f, -15.8f), new Vector3(0.6f, 4.3f, 0.6f), iron);
        AddVisualBox("FlywheelRimTop", new Vector3(0f, 4.3f, -15.8f), new Vector3(4.8f, 0.32f, 0.32f), brass);
        AddVisualBox("FlywheelRimBottom", new Vector3(0f, 0.5f, -15.8f), new Vector3(4.8f, 0.32f, 0.32f), brass);
        AddVisualBox("FlywheelRimLeft", new Vector3(-2.25f, 2.4f, -15.8f), new Vector3(0.32f, 4f, 0.32f), brass);
        AddVisualBox("FlywheelRimRight", new Vector3(2.25f, 2.4f, -15.8f), new Vector3(0.32f, 4f, 0.32f), brass);
        AddSphere("FlywheelHub", new Vector3(0f, 2.4f, -15.8f), 0.72f, glow);
        AddChild(new OmniLight3D
        {
            Name = "FlywheelLight",
            Position = new Vector3(0f, 2.4f, -15.8f),
            LightColor = new Color(0.48f, 0.84f, 0.68f),
            LightEnergy = 1.1f,
            OmniRange = 8f
        });
    }

    private static StandardMaterial3D MakeMaterial(Color albedo, float metallic = 0.05f, Color? emission = null)
    {
        var material = new StandardMaterial3D
        {
            AlbedoColor = albedo,
            Metallic = metallic,
            Roughness = 0.7f
        };
        if (albedo.A < 0.99f)
        {
            material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
        }

        if (emission.HasValue)
        {
            material.EmissionEnabled = true;
            material.Emission = emission.Value;
            material.EmissionEnergyMultiplier = 2f;
        }

        return material;
    }

    private StaticBody3D AddBox(string name, Vector3 position, Vector3 size, Material material)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        body.AddChild(new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material
        });
        body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size } });
        AddChild(body);
        return body;
    }

    private void AddVisualBox(string name, Vector3 position, Vector3 size, Material material)
    {
        AddChild(new MeshInstance3D
        {
            Name = name,
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material,
            Position = position
        });
    }

    private void AddSphere(string name, Vector3 position, float radius, Material material)
    {
        AddChild(new MeshInstance3D
        {
            Name = name,
            Mesh = new SphereMesh { Radius = radius, Height = radius * 2f },
            MaterialOverride = material,
            Position = position
        });
    }

    private void AddStoryInteractable(string name, Vector3 position, string prompt, string feedback, Material material, Vector3 size)
    {
        var interactable = new StoryInteractable
        {
            Name = name,
            Position = position,
            Prompt = prompt,
            Feedback = feedback,
            InteractRange = 6.2f,
            StoryEnabled = false
        };
        var body = new StaticBody3D { Name = "Body" };
        body.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material,
            Position = new Vector3(0f, size.Y * 0.5f, 0f)
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size },
            Position = new Vector3(0f, size.Y * 0.5f, 0f)
        });
        interactable.AddChild(body);
        interactable.AddChild(new Label3D
        {
            Name = "UseLabel",
            Text = prompt,
            Position = new Vector3(0f, size.Y + 0.45f, 0f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.92f, 0.74f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(interactable);
    }

    private void AddLabel(string name, string text, Vector3 position)
    {
        AddChild(new Label3D
        {
            Name = name,
            Text = text,
            Position = position,
            FontSize = 28,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.92f, 0.74f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
    }
}