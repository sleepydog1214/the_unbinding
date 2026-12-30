using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 4 greybox: a safe garden arrival, glass canopy, and quiet garden heart.
/// </summary>
public partial class GlassGardenLevel : Node3D
{
    public override void _Ready()
    {
        BuildGarden();
    }

    private void BuildGarden()
    {
        var moss = MakeMaterial(new Color(0.18f, 0.3f, 0.24f));
        var path = MakeMaterial(new Color(0.42f, 0.4f, 0.32f));
        var glass = MakeMaterial(new Color(0.36f, 0.72f, 0.68f, 0.78f), 0.18f);
        var leaf = MakeMaterial(new Color(0.32f, 0.58f, 0.38f));
        var brass = MakeMaterial(new Color(0.78f, 0.62f, 0.32f), 0.42f);
        var heart = MakeMaterial(new Color(0.34f, 0.82f, 0.62f), 0.08f, new Color(0.2f, 0.8f, 0.52f));

        AddBox("GardenFloor", new Vector3(0f, -0.25f, -8f), new Vector3(34f, 0.5f, 40f), moss);
        AddBox("GardenPath", new Vector3(0f, 0.02f, -7f), new Vector3(5.2f, 0.12f, 30f), path);
        AddBox("ArrivalStep", new Vector3(0f, 0.08f, 7.5f), new Vector3(9f, 0.16f, 4f), path);

        BuildCanopy(glass, brass);
        BuildPlanters(leaf, path);
        AddHeartPedestal(brass, heart);

        AddStoryInteractable(
            "GardenHeart",
            new Vector3(0f, 0f, -12.4f),
            "Touch the garden heart",
            "Three quiet pulses wait in the garden heart.",
            heart,
            new Vector3(0.9f, 1.4f, 0.9f));
        AddStoryInteractable(
            "OrinHintLectern",
            new Vector3(4.4f, 0f, -8.4f),
            "Ask Orin for a garden hint",
            "Orin can offer a gentle hint about the garden heart.",
            brass,
            new Vector3(0.7f, 1.1f, 0.22f));
        AddStoryInteractable(
            "FoundryHeading",
            new Vector3(0f, 0f, -20.6f),
            Chapter4StoryRules.HeadingPrompt(false),
            "A new heading has not yet been read.",
            brass,
            new Vector3(1.2f, 1.6f, 0.38f));

        AddLabel("LabelArrival", "Scene 1  Glass Garden Arrival", new Vector3(0f, 4.2f, 9.2f));
        AddLabel("LabelHeart", "Scene 2  The Quiet Heart", new Vector3(0f, 4.5f, -12.4f));
        AddLabel("LabelHeading", "The Clockwork Foundry heading", new Vector3(0f, 3.2f, -20.6f));
    }

    private void BuildCanopy(Material glass, Material brass)
    {
        foreach (var x in new[] { -7.5f, 7.5f })
        {
            AddVisualBox($"CanopyPost{x}", new Vector3(x, 3.2f, -7f), new Vector3(0.5f, 6.4f, 0.5f), glass);
            AddVisualBox($"CanopyRib{x}", new Vector3(x * 0.5f, 6.4f, -7f), new Vector3(0.5f, 0.4f, 15f), glass);
        }

        AddVisualBox("CanopyBrace", new Vector3(0f, 5.2f, -7f), new Vector3(0.2f, 0.2f, 15f), brass);
        AddVisualBox("HeartArchLeft", new Vector3(-2.2f, 2.2f, -12.4f), new Vector3(0.3f, 4.4f, 0.3f), brass);
        AddVisualBox("HeartArchRight", new Vector3(2.2f, 2.2f, -12.4f), new Vector3(0.3f, 4.4f, 0.3f), brass);
        AddVisualBox("HeartArchTop", new Vector3(0f, 4.4f, -12.4f), new Vector3(4.7f, 0.3f, 0.3f), brass);
    }

    private void BuildPlanters(Material leaf, Material path)
    {
        foreach (var x in new[] { -5.2f, 5.2f })
        {
            AddBox($"Planter{x}", new Vector3(x, 0.32f, -8f), new Vector3(2.2f, 0.65f, 3.2f), path);
            AddVisualBox($"GardenStem{x}", new Vector3(x, 1.5f, -8f), new Vector3(0.2f, 2.3f, 0.2f), leaf);
            AddSphere($"GardenBloom{x}", new Vector3(x, 2.8f, -8f), 0.75f, leaf);
        }

        AddBox("MossSeat", new Vector3(-4.4f, 0.32f, -15.5f), new Vector3(2.4f, 0.65f, 1.4f), path);
        AddBox("MossSeatRight", new Vector3(4.4f, 0.32f, -15.5f), new Vector3(2.4f, 0.65f, 1.4f), path);
    }

    private void AddHeartPedestal(Material brass, Material heart)
    {
        AddBox("HeartBase", new Vector3(0f, 0.3f, -12.4f), new Vector3(2.2f, 0.6f, 2.2f), brass);
        AddSphere("HeartGlow", new Vector3(0f, 2.1f, -12.4f), 0.8f, heart);
        AddChild(new OmniLight3D
        {
            Name = "HeartLight",
            Position = new Vector3(0f, 2.4f, -12.4f),
            LightColor = new Color(0.38f, 0.92f, 0.66f),
            LightEnergy = 1.5f,
            OmniRange = 9f
        });
    }

    private static StandardMaterial3D MakeMaterial(Color albedo, float metallic = 0.05f, Color? emission = null)
    {
        var material = new StandardMaterial3D
        {
            AlbedoColor = albedo,
            Metallic = metallic,
            Roughness = 0.68f
        };
        if (albedo.A < 0.99f)
        {
            material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
        }

        if (emission.HasValue)
        {
            material.EmissionEnabled = true;
            material.Emission = emission.Value;
            material.EmissionEnergyMultiplier = 2.2f;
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
            Modulate = new Color(1f, 0.93f, 0.78f),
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
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
    }
}