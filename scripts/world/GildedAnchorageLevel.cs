using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 8 greybox: the Syndicate's Gilded Anchorage in the Drift, with the toll-barge
/// at the arrival steps, The Lantern chained at the east pier, three snare clamps, and the way out.
/// </summary>
public partial class GildedAnchorageLevel : Node3D
{
    public static readonly Vector3 LanternMooring = new(11.6f, 0.2f, -4f);
    public static readonly Vector3 BreakoutOffset = new(12f, 1.6f, -38f);
    public static readonly Vector3 MarrowPosition = new(-2.4f, 0.12f, 1.6f);

    private Node3D? _lantern;
    private StandardMaterial3D? _releasedMaterial;

    public override void _Ready()
    {
        BuildAnchorage();
    }

    public void SetClampReleased(int index, int clampsReleased)
    {
        var chain = GetNodeOrNull<MeshInstance3D>($"SnareChain{index + 1}");
        if (chain != null)
        {
            chain.Visible = false;
        }

        var clamp = GetNodeOrNull<MeshInstance3D>($"ClampJaw{index + 1}");
        if (clamp != null && _releasedMaterial != null)
        {
            clamp.MaterialOverride = _releasedMaterial;
            clamp.Position = new Vector3(clamp.Position.X, 0.2f, clamp.Position.Z);
        }

        var progress = GetNodeOrNull<Label3D>("ClampProgressLabel");
        if (progress != null)
        {
            progress.Text = $"Snare clamps open  {Mathf.Clamp(clampsReleased, 0, Chapter8Mechanism.ClampCount)} / {Chapter8Mechanism.ClampCount}";
        }

        var status = GetNodeOrNull<Label3D>("LanternStatusLabel");
        if (status != null && clampsReleased >= Chapter8Mechanism.ClampCount)
        {
            status.Text = "The Lantern floats free";
            status.Modulate = new Color(0.7f, 1f, 0.85f);
        }
    }

    /// <summary>Sails The Lantern out of the anchorage. Zero is at the pier; one is gone into the fog.</summary>
    public void SetBreakoutProgress(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        var eased = t * t * (3f - 2f * t);
        if (_lantern != null)
        {
            _lantern.Position = LanternMooring + BreakoutOffset * eased;
            _lantern.Visible = t < 0.999f;
        }

        var bells = GetNodeOrNull<OmniLight3D>("AlarmLight");
        if (bells != null)
        {
            bells.LightEnergy = t > 0.15f ? 1.6f + Mathf.Sin(t * 40f) * 0.8f : 0f;
        }
    }

    public void SetUnderWay()
    {
        SetBreakoutProgress(1f);
        var status = GetNodeOrNull<Label3D>("LanternStatusLabel");
        if (status != null)
        {
            status.Text = "The Lantern is under way";
            status.Modulate = new Color(1f, 0.9f, 0.55f);
        }
    }

    private void BuildAnchorage()
    {
        var plank = MakeMaterial(new Color(0.34f, 0.26f, 0.19f));
        var rail = MakeMaterial(new Color(0.24f, 0.19f, 0.15f));
        var gilt = MakeMaterial(new Color(0.84f, 0.66f, 0.22f), 0.6f, new Color(0.3f, 0.2f, 0.04f));
        var iron = MakeMaterial(new Color(0.22f, 0.23f, 0.25f), 0.5f);
        var brass = MakeMaterial(new Color(0.72f, 0.58f, 0.34f), 0.42f);
        var wood = MakeMaterial(new Color(0.42f, 0.3f, 0.18f), 0.1f);
        var sail = MakeMaterial(new Color(0.86f, 0.8f, 0.66f));
        _releasedMaterial = MakeMaterial(new Color(0.46f, 0.84f, 0.74f), 0.4f, new Color(0.16f, 0.6f, 0.5f));

        AddBox("AnchoragePier", new Vector3(0f, -0.25f, -4f), new Vector3(16f, 0.5f, 28f), plank);
        AddBox("RailWest", new Vector3(-8f, 0.55f, -4f), new Vector3(0.24f, 1.1f, 28f), rail);
        AddBox("RailEast", new Vector3(8f, 0.55f, -4f), new Vector3(0.24f, 1.1f, 28f), rail);
        AddBox("RailFar", new Vector3(0f, 0.55f, -18f), new Vector3(16f, 1.1f, 0.24f), rail);
        AddBox("RailNear", new Vector3(0f, 0.55f, 10f), new Vector3(16f, 1.1f, 0.24f), rail);

        AddVisualBox("TollBargeHull", new Vector3(-4f, -0.6f, 12.6f), new Vector3(2.2f, 0.9f, 4.2f), plank);
        BuildSyndicateSkiffs(gilt);
        BuildBellTower(iron, gilt);
        BuildLantern(wood, sail, brass);
        BuildClamps(iron);

        AddStoryInteractable(
            "HarbormasterLedger",
            new Vector3(-3.6f, 0f, -0.4f),
            "Read the harbormaster’s ledger",
            "A Syndicate ledger of moorings, tolls, and clamp keys.",
            brass,
            new Vector3(0.8f, 1.3f, 0.4f));
        AddStoryInteractable(
            "LanternHelm",
            new Vector3(6.6f, 0f, -12.6f),
            Chapter8StoryRules.HelmPrompt,
            "The Lantern’s gangway rests against the pier.",
            brass,
            new Vector3(0.9f, 1.2f, 0.5f));
        AddStoryInteractable(
            "OrinAnchorageHint",
            new Vector3(3.4f, 0f, 4.6f),
            "Ask Orin for an anchorage hint",
            "Orin can offer a gentle hint about the snare clamps.",
            brass,
            new Vector3(0.7f, 1.2f, 0.24f));

        AddLabel("LabelArrival", "Scene 1  The Gilded Anchorage", new Vector3(0f, 4.2f, 8.6f));
        AddLabel("LabelLedger", "Harbormaster’s ledger", new Vector3(-3.6f, 2.6f, -0.4f));
        AddLabel("LabelHelm", "Gangway to The Lantern", new Vector3(6.6f, 2.8f, -12.6f));
        AddLabel("ClampProgressLabel", "Snare clamps open  0 / 3", new Vector3(3.2f, 3.2f, -4f));
        AddLabel("LanternStatusLabel", "The Lantern, chained at the pier", new Vector3(3.2f, 2.4f, -4f));
        SetBreakoutProgress(0f);
    }

    private void BuildSyndicateSkiffs(Material gilt)
    {
        foreach (var z in new[] { -2f, -11f })
        {
            AddVisualBox($"SyndicateSkiff{z}", new Vector3(-11f, 0.2f, z), new Vector3(2.4f, 1.2f, 6f), gilt);
        }

        AddLabel("LabelSkiffs", "Syndicate skiffs, lightly crewed", new Vector3(-10.4f, 2.4f, -6.5f));
    }

    private void BuildBellTower(Material iron, Material gilt)
    {
        AddBox("BellTowerBase", new Vector3(-5.4f, 0.6f, -15.6f), new Vector3(2.4f, 1.2f, 2.4f), iron);
        AddVisualBox("BellTower", new Vector3(-5.4f, 3.4f, -15.6f), new Vector3(1.2f, 5.6f, 1.2f), iron);
        AddVisualBox("AlarmBell", new Vector3(-5.4f, 6.6f, -15.6f), new Vector3(1f, 0.9f, 1f), gilt);
        AddChild(new OmniLight3D
        {
            Name = "AlarmLight",
            Position = new Vector3(-5.4f, 7.4f, -15.6f),
            LightColor = new Color(1f, 0.4f, 0.24f),
            LightEnergy = 0f,
            OmniRange = 14f
        });
    }

    private void BuildLantern(Material wood, Material sail, Material brass)
    {
        _lantern = new Node3D { Name = "LanternHull", Position = LanternMooring };
        _lantern.AddChild(CreateVisualBox("Hull", new Vector3(0f, 0.9f, 0f), new Vector3(3f, 1.8f, 10f), wood));
        _lantern.AddChild(CreateVisualBox("Deck", new Vector3(0f, 1.86f, 0f), new Vector3(2.7f, 0.12f, 9.4f), brass));
        _lantern.AddChild(CreateVisualBox("Mast", new Vector3(0f, 4.6f, -0.6f), new Vector3(0.24f, 5.4f, 0.24f), wood));
        _lantern.AddChild(CreateVisualBox("Sail", new Vector3(0f, 5f, -0.3f), new Vector3(0.06f, 3.6f, 3.4f), sail));
        _lantern.AddChild(new Label3D
        {
            Name = "LanternName",
            Text = "The Lantern",
            Position = new Vector3(0f, 8f, 0f),
            FontSize = 28,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.94f, 0.82f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.08f, 0.1f, 0.14f)
        });
        AddChild(_lantern);
    }

    private void BuildClamps(Material iron)
    {
        var zs = new[] { 0.2f, -4f, -8.2f };
        for (var index = 0; index < Chapter8Mechanism.ClampCount; index++)
        {
            var position = new Vector3(6.6f, 0f, zs[index]);
            AddStoryInteractable(
                $"SnareClamp{index + 1}",
                position,
                Chapter8StoryRules.ClampPrompt(index, false),
                $"The {Chapter8StoryRules.ClampNames[index].ToLowerInvariant()} bites into The Lantern’s hull.",
                iron,
                new Vector3(0.9f, 1.1f, 0.9f));
            AddChild(CreateVisualBox(
                $"SnareChain{index + 1}",
                new Vector3(8.6f, 1.1f, zs[index]),
                new Vector3(3.2f, 0.12f, 0.12f),
                iron));
            AddChild(CreateVisualBox(
                $"ClampJaw{index + 1}",
                new Vector3(7.6f, 1.2f, zs[index]),
                new Vector3(0.4f, 0.5f, 0.6f),
                iron));
            AddLabel($"LabelClamp{index + 1}", Chapter8StoryRules.ClampNames[index], position + new Vector3(0f, 2.4f, 0f));
        }
    }

    private static StandardMaterial3D MakeMaterial(Color albedo, float metallic = 0.05f, Color? emission = null)
    {
        var material = new StandardMaterial3D
        {
            AlbedoColor = albedo,
            Metallic = metallic,
            Roughness = 0.72f
        };
        if (albedo.A < 0.99f)
        {
            material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
        }

        if (emission.HasValue)
        {
            material.EmissionEnabled = true;
            material.Emission = emission.Value;
            material.EmissionEnergyMultiplier = 1.6f;
        }

        return material;
    }

    private StaticBody3D AddBox(string name, Vector3 position, Vector3 size, Material material)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        body.AddChild(CreateVisualBox("Mesh", Vector3.Zero, size, material));
        body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = size } });
        AddChild(body);
        return body;
    }

    private void AddVisualBox(string name, Vector3 position, Vector3 size, Material material)
    {
        AddChild(CreateVisualBox(name, position, size, material));
    }

    private static MeshInstance3D CreateVisualBox(string name, Vector3 position, Vector3 size, Material material)
    {
        return new MeshInstance3D
        {
            Name = name,
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material,
            Position = position
        };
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
        body.AddChild(CreateVisualBox("Mesh", new Vector3(0f, size.Y * 0.5f, 0f), size, material));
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
            Modulate = new Color(1f, 0.94f, 0.82f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.1f, 0.1f, 0.14f)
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
            Modulate = new Color(1f, 0.94f, 0.82f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.1f, 0.1f, 0.14f)
        });
    }
}
