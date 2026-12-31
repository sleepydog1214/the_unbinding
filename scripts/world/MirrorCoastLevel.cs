using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 6 greybox: a quiet inlet, reflective shore mirror, and safe crossing.
/// </summary>
public partial class MirrorCoastLevel : Node3D
{
    private Node3D? _mirrorAssembly;
    private StandardMaterial3D? _mirrorMaterial;
    private StandardMaterial3D? _crossingMaterial;

    public override void _Ready()
    {
        BuildCoast();
    }

    public void SetMirrorStage(int turns)
    {
        var stage = Mathf.Clamp(turns, 0, Chapter6Mechanism.RequiredMirrorTurns);
        if (_mirrorAssembly != null)
        {
            _mirrorAssembly.Rotation = new Vector3(0f, Mathf.DegToRad(stage * 24f), 0f);
        }

        if (_mirrorMaterial != null)
        {
            var aligned = stage == Chapter6Mechanism.RequiredMirrorTurns;
            _mirrorMaterial.AlbedoColor = aligned
                ? new Color(0.52f, 0.96f, 0.9f)
                : new Color(0.44f + stage * 0.04f, 0.67f + stage * 0.05f, 0.76f + stage * 0.04f);
            _mirrorMaterial.Emission = aligned
                ? new Color(0.28f, 0.92f, 0.83f)
                : new Color(0.12f, 0.3f + stage * 0.1f, 0.4f + stage * 0.08f);
        }

        for (var index = 1; index <= Chapter6Mechanism.RequiredMirrorTurns; index++)
        {
            var segment = GetNodeOrNull<MeshInstance3D>($"ReflectionSegment{index}");
            if (segment == null || _crossingMaterial == null)
            {
                continue;
            }

            var lit = stage >= index;
            segment.MaterialOverride = lit
                ? _crossingMaterial
                : new StandardMaterial3D
                {
                    AlbedoColor = new Color(0.16f, 0.23f, 0.26f),
                    Metallic = 0.18f,
                    Roughness = 0.82f
                };
        }

        var progress = GetNodeOrNull<Label3D>("MirrorProgressLabel");
        if (progress != null)
        {
            progress.Text = stage >= Chapter6Mechanism.RequiredMirrorTurns
                ? "Reflections aligned  3 / 3"
                : $"Reflections aligned  {stage} / {Chapter6Mechanism.RequiredMirrorTurns}";
        }
    }

    public void SetCrossingStabilized()
    {
        var light = GetNodeOrNull<OmniLight3D>("CrossingLight");
        if (light != null)
        {
            light.LightEnergy = 1.8f;
        }

        var label = GetNodeOrNull<Label3D>("CrossingStatusLabel");
        if (label != null)
        {
            label.Text = "A steady shore path";
            label.Modulate = new Color(0.65f, 1f, 0.85f);
        }
    }

    private void BuildCoast()
    {
        var sand = MakeMaterial(new Color(0.36f, 0.32f, 0.25f));
        var shorePath = MakeMaterial(new Color(0.54f, 0.48f, 0.34f), 0.08f);
        var wetSand = MakeMaterial(new Color(0.2f, 0.34f, 0.36f), 0.12f);
        var water = MakeMaterial(new Color(0.11f, 0.38f, 0.48f, 0.78f), 0.26f);
        var rock = MakeMaterial(new Color(0.26f, 0.32f, 0.31f), 0.04f);
        var brass = MakeMaterial(new Color(0.72f, 0.58f, 0.34f), 0.42f);
        var reflection = MakeMaterial(new Color(0.44f, 0.67f, 0.76f), 0.18f, new Color(0.12f, 0.3f, 0.4f));
        _mirrorMaterial = MakeMaterial(new Color(0.44f, 0.67f, 0.76f), 0.72f, new Color(0.12f, 0.3f, 0.4f));
        _crossingMaterial = MakeMaterial(new Color(0.4f, 0.82f, 0.72f), 0.22f, new Color(0.2f, 0.86f, 0.72f));

        AddBox("CoastFloor", new Vector3(0f, -0.25f, -7f), new Vector3(34f, 0.5f, 38f), sand);
        AddBox("ArrivalBeach", new Vector3(0f, 0.02f, 7.5f), new Vector3(12f, 0.12f, 5f), shorePath);
        AddBox("WestBank", new Vector3(-5.3f, 0.02f, -7f), new Vector3(5.8f, 0.14f, 22f), wetSand);
        AddBox("EastBank", new Vector3(5.3f, 0.02f, -7f), new Vector3(5.8f, 0.14f, 22f), wetSand);

        AddVisualBox("InletWater", new Vector3(0f, -0.04f, -11.2f), new Vector3(5.1f, 0.12f, 23f), water);
        AddVisualBox("FarShore", new Vector3(0f, 0.06f, -19.2f), new Vector3(13f, 0.16f, 5f), shorePath);
        BuildShoreDetails(rock, brass, reflection);
        BuildMirror(brass);
        BuildCrossing(brass);

        AddStoryInteractable(
            "TideMarker",
            new Vector3(-3.2f, 0f, -2.7f),
            "Read the tide marker",
            "The tide marker shows the safe waterline and three shore reflections.",
            brass,
            new Vector3(0.8f, 1.5f, 0.3f));
        AddStoryInteractable(
            "ShoreMirror",
            new Vector3(0f, 0f, -8.8f),
            Chapter6StoryRules.MirrorPrompt(0),
            "The shore mirror catches several overlapping reflections.",
            reflection,
            new Vector3(0.9f, 1.5f, 0.55f));
        AddStoryInteractable(
            "ShoreCrossing",
            new Vector3(0f, 0f, -17.3f),
            Chapter6StoryRules.CrossingPrompt,
            "The crossing glimmers just beyond the inlet.",
            brass,
            new Vector3(1.05f, 1.4f, 0.45f));
        AddStoryInteractable(
            "OrinCoastHint",
            new Vector3(4.2f, 0f, -4.8f),
            "Ask Orin for a coast hint",
            "Orin can offer a gentle hint about the coast reflections.",
            brass,
            new Vector3(0.7f, 1.2f, 0.24f));

        AddStoryInteractable(
            "TollstoneHeading",
            new Vector3(3.6f, 0f, -19.6f),
            Chapter6StoryRules.Chapter7HeadingPrompt(false),
            "A faint heading glimmers past the far shore.",
            brass,
            new Vector3(0.8f, 1.6f, 0.3f));

        AddLabel("LabelArrival", "Scene 1  The Mirror Coast", new Vector3(0f, 4.2f, 8.8f));
        AddLabel("LabelHeading", "The Tollstone heading", new Vector3(3.6f, 3.0f, -19.6f));
        AddLabel("LabelTideMarker", "Tide marker  /  safe waterline", new Vector3(-3.2f, 2.8f, -2.7f));
        AddLabel("LabelMirror", "Shore mirror", new Vector3(0f, 4.5f, -8.8f));
        AddLabel("MirrorProgressLabel", "Reflections aligned  0 / 3", new Vector3(0f, 3.35f, -10.2f));
        AddLabel("CrossingStatusLabel", "A wavering path across the inlet", new Vector3(0f, 2.5f, -17.3f));
        SetMirrorStage(0);
    }

    private void BuildShoreDetails(Material rock, Material brass, Material reflection)
    {
        foreach (var x in new[] { -8.2f, 8.2f })
        {
            AddVisualBox($"CoastMarker{x}", new Vector3(x, 1.5f, -7f), new Vector3(0.28f, 3f, 0.28f), brass);
            AddVisualBox($"CoastMarkerCap{x}", new Vector3(x, 3.1f, -7f), new Vector3(0.7f, 0.22f, 0.7f), reflection);
        }

        AddSphere("WestShoreRock", new Vector3(-7.1f, 0.62f, -10.5f), 1.35f, rock);
        AddSphere("EastShoreRock", new Vector3(7.2f, 0.78f, -15.2f), 1.55f, rock);
        AddSphere("FarShoreRock", new Vector3(-5.5f, 0.55f, -19.4f), 1.2f, rock);
        AddVisualBox("TideMarkerPost", new Vector3(-3.2f, 1.1f, -2.7f), new Vector3(0.22f, 2.2f, 0.22f), brass);
    }

    private void BuildMirror(Material brass)
    {
        _mirrorAssembly = new Node3D
        {
            Name = "MirrorAssembly",
            Position = new Vector3(0f, 0f, -8.8f)
        };
        _mirrorAssembly.AddChild(CreateVisualBox("MirrorBacking", new Vector3(0f, 2.2f, 0f), new Vector3(2.6f, 2.8f, 0.24f), brass));
        _mirrorAssembly.AddChild(CreateVisualBox("MirrorSurface", new Vector3(0f, 2.2f, -0.16f), new Vector3(2.2f, 2.4f, 0.12f), _mirrorMaterial!));
        _mirrorAssembly.AddChild(CreateVisualBox("MirrorFoot", new Vector3(0f, 0.2f, 0f), new Vector3(3.2f, 0.4f, 1.2f), brass));
        AddChild(_mirrorAssembly);
    }

    private void BuildCrossing(Material brass)
    {
        for (var index = 1; index <= Chapter6Mechanism.RequiredMirrorTurns; index++)
        {
            var segment = CreateVisualBox(
                $"ReflectionSegment{index}",
                new Vector3(0f, 0.14f, -11.5f - index * 1.8f),
                new Vector3(4.1f, 0.16f, 0.9f),
                MakeMaterial(new Color(0.16f, 0.23f, 0.26f), 0.18f));
            AddChild(segment);
        }

        AddVisualBox("CrossingEdgeLeft", new Vector3(-2.2f, 0.26f, -17.3f), new Vector3(0.24f, 0.44f, 0.5f), brass);
        AddVisualBox("CrossingEdgeRight", new Vector3(2.2f, 0.26f, -17.3f), new Vector3(0.24f, 0.44f, 0.5f), brass);
        AddChild(new OmniLight3D
        {
            Name = "CrossingLight",
            Position = new Vector3(0f, 1.4f, -17.3f),
            LightColor = new Color(0.38f, 0.94f, 0.78f),
            LightEnergy = 0.2f,
            OmniRange = 7f
        });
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
            OutlineModulate = new Color(0.08f, 0.14f, 0.17f)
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
            OutlineModulate = new Color(0.08f, 0.14f, 0.17f)
        });
    }
}