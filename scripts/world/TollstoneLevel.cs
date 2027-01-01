using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 7 greybox: the Tollstone waystation at the edge of the Drift, The Lantern
/// at its mooring, Vane's skiff in the fog, three drift anchors, and the toll-light beacon.
/// </summary>
public partial class TollstoneLevel : Node3D
{
    public static readonly Vector3 SkiffStart = new(-11f, 0.4f, -9f);
    public static readonly Vector3 LanternMooring = new(11.6f, 0.2f, -4f);

    private static readonly Vector3 SkiffAtBow = new(12.4f, 0.4f, -12.5f);
    private static readonly Vector3 TowOffset = new(16f, 0f, -34f);

    private Node3D? _lantern;
    private Node3D? _skiff;
    private MeshInstance3D? _mooringLine;
    private MeshInstance3D? _snareChain;
    private StandardMaterial3D? _anchorSetMaterial;
    private StandardMaterial3D? _beaconCapMaterial;

    public Vector3 SkiffDeckPosition => (_skiff?.GlobalPosition ?? SkiffStart) + new Vector3(0f, 1.2f, 0f);

    public override void _Ready()
    {
        BuildTollstone();
    }

    /// <summary>Plays Vane's snare and tow. Zero is the moored Lantern; one is both ships lost in the fog.</summary>
    public void SetAmbushProgress(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        var approach = Mathf.Clamp(t / 0.35f, 0f, 1f);
        var tow = Mathf.Clamp((t - 0.35f) / 0.65f, 0f, 1f);
        tow = tow * tow * (3f - 2f * tow);

        var skiff = SkiffStart.Lerp(SkiffAtBow, approach) + TowOffset * tow;
        var lantern = LanternMooring + TowOffset * tow;
        if (_skiff != null)
        {
            _skiff.Position = skiff;
        }

        if (_lantern != null)
        {
            _lantern.Position = lantern;
            _lantern.Visible = t < 0.999f;
        }

        if (_skiff != null)
        {
            _skiff.Visible = t < 0.999f;
        }

        if (_mooringLine != null)
        {
            _mooringLine.Visible = t < 0.3f;
        }

        if (_snareChain != null)
        {
            var bow = lantern + new Vector3(0f, 1.4f, -4.6f);
            var stern = skiff + new Vector3(0f, 1.2f, 2.6f);
            var span = stern - bow;
            _snareChain.Visible = t > 0.2f && t < 0.999f;
            if (span.LengthSquared() > 0.01f)
            {
                _snareChain.Position = bow + span * 0.5f;
                _snareChain.Scale = new Vector3(1f, 1f, Mathf.Max(span.Length(), 0.1f));
                _snareChain.LookAt(stern, Vector3.Up);
            }
        }
    }

    public void SetAdrift()
    {
        SetAmbushProgress(1f);
        var label = GetNodeOrNull<Label3D>("LabelLantern");
        if (label != null)
        {
            label.Text = "The Lantern is gone";
            label.Modulate = new Color(1f, 0.72f, 0.6f);
        }

        var drift = GetNodeOrNull<Label3D>("DriftStatusLabel");
        if (drift != null)
        {
            drift.Text = "The Tollstone drifts loose";
        }
    }

    public void SetAnchorSet(int index, int anchorsSet)
    {
        var chain = GetNodeOrNull<MeshInstance3D>($"AnchorChain{index + 1}");
        if (chain != null)
        {
            chain.Position = new Vector3(chain.Position.X, -0.9f, chain.Position.Z);
            if (_anchorSetMaterial != null)
            {
                chain.MaterialOverride = _anchorSetMaterial;
            }
        }

        var progress = GetNodeOrNull<Label3D>("AnchorProgressLabel");
        if (progress != null)
        {
            progress.Text = $"Drift anchors set  {Mathf.Clamp(anchorsSet, 0, Chapter7Mechanism.AnchorCount)} / {Chapter7Mechanism.AnchorCount}";
        }

        var drift = GetNodeOrNull<Label3D>("DriftStatusLabel");
        if (drift != null && anchorsSet >= Chapter7Mechanism.AnchorCount)
        {
            drift.Text = "The Tollstone rests in the current";
            drift.Modulate = new Color(0.7f, 1f, 0.85f);
        }
    }

    public void SetBeaconLit()
    {
        var light = GetNodeOrNull<OmniLight3D>("BeaconLight");
        if (light != null)
        {
            light.LightEnergy = 3.2f;
            light.OmniRange = 22f;
        }

        if (_beaconCapMaterial != null)
        {
            _beaconCapMaterial.Emission = new Color(1f, 0.78f, 0.32f);
            _beaconCapMaterial.EmissionEnergyMultiplier = 3.2f;
        }

        var label = GetNodeOrNull<Label3D>("LabelBeacon");
        if (label != null)
        {
            label.Text = "The distress beacon burns";
            label.Modulate = new Color(1f, 0.86f, 0.5f);
        }

        var barge = GetNodeOrNull<Label3D>("LabelTollBarge");
        if (barge != null)
        {
            barge.Text = "An old Wayfarer toll-barge";
            barge.Modulate = new Color(0.8f, 1f, 0.9f);
        }
    }

    private void BuildTollstone()
    {
        var plank = MakeMaterial(new Color(0.36f, 0.27f, 0.2f));
        var stone = MakeMaterial(new Color(0.3f, 0.31f, 0.34f), 0.04f);
        var rail = MakeMaterial(new Color(0.24f, 0.19f, 0.15f));
        var brass = MakeMaterial(new Color(0.72f, 0.58f, 0.34f), 0.42f);
        var iron = MakeMaterial(new Color(0.22f, 0.23f, 0.25f), 0.5f);
        var gilt = MakeMaterial(new Color(0.84f, 0.66f, 0.22f), 0.6f, new Color(0.3f, 0.2f, 0.04f));
        var lanternWood = MakeMaterial(new Color(0.42f, 0.3f, 0.18f), 0.1f);
        var sail = MakeMaterial(new Color(0.86f, 0.8f, 0.66f));
        var rope = MakeMaterial(new Color(0.55f, 0.46f, 0.3f));
        _anchorSetMaterial = MakeMaterial(new Color(0.46f, 0.84f, 0.74f), 0.4f, new Color(0.16f, 0.6f, 0.5f));
        _beaconCapMaterial = MakeMaterial(new Color(0.9f, 0.74f, 0.4f), 0.3f, new Color(0.24f, 0.16f, 0.06f));

        AddBox("TollstoneDeck", new Vector3(0f, -0.25f, -4f), new Vector3(16f, 0.5f, 28f), plank);
        AddBox("RailWest", new Vector3(-8f, 0.55f, -4f), new Vector3(0.24f, 1.1f, 28f), rail);
        AddBox("RailEast", new Vector3(8f, 0.55f, -4f), new Vector3(0.24f, 1.1f, 28f), rail);
        AddBox("RailStern", new Vector3(0f, 0.55f, -18f), new Vector3(16f, 1.1f, 0.24f), rail);
        AddBox("RailBow", new Vector3(0f, 0.55f, 10f), new Vector3(16f, 1.1f, 0.24f), rail);
        AddVisualBox("TollstoneFoundation", new Vector3(0f, -2.6f, -4f), new Vector3(13f, 4.2f, 24f), stone);

        BuildTollLight(stone, brass);
        BuildLantern(lanternWood, sail, brass, rope);
        BuildSkiff(gilt, iron);
        BuildAnchors(iron);

        AddStoryInteractable(
            "DriftLog",
            new Vector3(-3.2f, 0f, 2.2f),
            "Read the Tollstone drift log",
            "The drift log is a ledger of tolls and currents, chained to its stand.",
            brass,
            new Vector3(0.8f, 1.3f, 0.4f));
        AddStoryInteractable(
            "VesperFlourish",
            new Vector3(0f, 0f, -3.4f),
            Chapter7StoryRules.RepelPrompt,
            "Vesper waits for your signal.",
            brass,
            new Vector3(0.6f, 0.4f, 0.6f));
        AddStoryInteractable(
            "DistressBeacon",
            new Vector3(0f, 0f, -12.2f),
            Chapter7StoryRules.BeaconPrompt,
            "The toll-light’s old beacon is cold.",
            brass,
            new Vector3(1f, 1.2f, 0.5f));
        AddStoryInteractable(
            "OrinDriftHint",
            new Vector3(4.2f, 0f, 1.4f),
            "Ask Orin for a Drift hint",
            "Orin can offer a gentle hint about the drift anchors.",
            brass,
            new Vector3(0.7f, 1.2f, 0.24f));

        AddStoryInteractable(
            "TollBarge",
            new Vector3(-4.2f, 0f, -16.8f),
            Chapter7StoryRules.TollBargePrompt(false),
            "Something rocks in the dark under the stern rail.",
            iron,
            new Vector3(0.9f, 0.9f, 0.5f));
        AddVisualBox("TollBargeHull", new Vector3(-4.2f, -0.6f, -20.2f), new Vector3(2.2f, 0.9f, 4.2f), plank);

        AddLabel("LabelArrival", "Scene 1  The Tollstone", new Vector3(0f, 4.2f, 8.6f));
        AddLabel("LabelTollBarge", "Stern rail", new Vector3(-4.2f, 2.2f, -16.8f));
        AddLabel("LabelDriftLog", "Drift log", new Vector3(-3.2f, 2.6f, 2.2f));
        AddLabel("LabelBeacon", "Toll-light beacon", new Vector3(0f, 7.6f, -14f));
        AddLabel("AnchorProgressLabel", "Drift anchors set  0 / 3", new Vector3(0f, 3.2f, -8f));
        AddLabel("DriftStatusLabel", "Moored at the edge of the Drift", new Vector3(0f, 2.4f, -8f));
        SetAmbushProgress(0f);
    }

    private void BuildTollLight(Material stone, Material brass)
    {
        AddBox("TollLightBase", new Vector3(0f, 0.6f, -15f), new Vector3(3.2f, 1.2f, 3.2f), stone);
        AddVisualBox("TollLightTower", new Vector3(0f, 3.6f, -15f), new Vector3(1.6f, 6f, 1.6f), stone);
        AddVisualBox("TollLightCap", new Vector3(0f, 6.9f, -15f), new Vector3(2.2f, 0.6f, 2.2f), _beaconCapMaterial!);
        AddVisualBox("TollLightRing", new Vector3(0f, 6.4f, -15f), new Vector3(2.6f, 0.2f, 2.6f), brass);
        AddChild(new OmniLight3D
        {
            Name = "BeaconLight",
            Position = new Vector3(0f, 7.4f, -15f),
            LightColor = new Color(1f, 0.8f, 0.44f),
            LightEnergy = 0.15f,
            OmniRange = 6f
        });
    }

    private void BuildLantern(Material wood, Material sail, Material brass, Material rope)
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

        _mooringLine = CreateVisualBox("MooringLine", new Vector3(9.4f, 1.2f, -4f), new Vector3(3.2f, 0.08f, 0.08f), rope);
        AddChild(_mooringLine);
        AddLabel("LabelLantern", "Moored at the east rail", new Vector3(9.6f, 2.6f, 1.2f));
    }

    private void BuildSkiff(Material gilt, Material iron)
    {
        _skiff = new Node3D { Name = "VaneSkiff", Position = SkiffStart };
        _skiff.AddChild(CreateVisualBox("Hull", new Vector3(0f, 0.6f, 0f), new Vector3(2.4f, 1.2f, 6f), gilt));
        _skiff.AddChild(CreateVisualBox("Prow", new Vector3(0f, 1.3f, -2.6f), new Vector3(1.2f, 0.6f, 1f), iron));
        var vaneMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.62f, 0.16f, 0.2f),
            Roughness = 0.55f,
            Metallic = 0.12f
        };
        _skiff.AddChild(new MeshInstance3D
        {
            Name = "VaneBody",
            Mesh = new CapsuleMesh { Radius = 0.32f, Height = 1.8f },
            MaterialOverride = vaneMaterial,
            Position = new Vector3(0f, 2.1f, 0.6f)
        });
        _skiff.AddChild(new Label3D
        {
            Name = "VaneName",
            Text = "Captain Vane",
            Position = new Vector3(0f, 3.5f, 0.6f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.86f, 0.6f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.08f, 0.06f)
        });
        AddChild(_skiff);

        _snareChain = CreateVisualBox("SnareChain", Vector3.Zero, new Vector3(0.12f, 0.12f, 1f), iron);
        _snareChain.Visible = false;
        AddChild(_snareChain);
    }

    private void BuildAnchors(Material iron)
    {
        var positions = new[]
        {
            new Vector3(-6.6f, 0f, -2.6f),
            new Vector3(6.6f, 0f, -7.4f),
            new Vector3(-6.6f, 0f, -12.4f)
        };

        for (var index = 0; index < Chapter7Mechanism.AnchorCount; index++)
        {
            var position = positions[index];
            AddStoryInteractable(
                $"DriftAnchor{index + 1}",
                position,
                Chapter7StoryRules.AnchorPrompt(index, false),
                $"The {Chapter7StoryRules.AnchorNames[index].ToLowerInvariant()} hangs slack from its winch.",
                iron,
                new Vector3(0.9f, 1.1f, 0.9f));
            var outboard = position.X < 0f ? -1.1f : 1.1f;
            AddChild(CreateVisualBox(
                $"AnchorChain{index + 1}",
                new Vector3(position.X + outboard, 0.6f, position.Z),
                new Vector3(0.14f, 1.6f, 0.14f),
                iron));
            AddLabel($"LabelAnchor{index + 1}", Chapter7StoryRules.AnchorNames[index], position + new Vector3(0f, 2.4f, 0f));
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
