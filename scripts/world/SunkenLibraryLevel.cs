using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 2 greybox: arrival dock, flooded archive hall, Orin’s alcove,
/// archive-lens gallery, and the sleeping waystone. Geometry stays open so the
/// third-person camera has room around the captain.
/// </summary>
public partial class SunkenLibraryLevel : Node3D
{
    public override void _Ready()
    {
        BuildLibrary();
    }

    private void BuildLibrary()
    {
        var stone = MakeMaterial(new Color(0.34f, 0.38f, 0.42f));
        var wetStone = MakeMaterial(new Color(0.26f, 0.34f, 0.38f));
        var timber = MakeMaterial(new Color(0.42f, 0.30f, 0.2f));
        var brass = MakeMaterial(new Color(0.72f, 0.55f, 0.24f), 0.35f);
        var lantern = MakeMaterial(new Color(1f, 0.82f, 0.42f), 0.1f, new Color(1f, 0.72f, 0.28f));
        var hull = MakeMaterial(new Color(0.62f, 0.48f, 0.28f), 0.4f);
        var deck = MakeMaterial(new Color(0.5f, 0.34f, 0.2f));
        var rail = MakeMaterial(new Color(0.28f, 0.32f, 0.36f));
        var water = MakeMaterial(new Color(0.16f, 0.38f, 0.48f, 0.55f), 0.08f, new Color(0.18f, 0.46f, 0.58f));
        var stack = MakeMaterial(new Color(0.38f, 0.28f, 0.22f));
        var waystone = MakeMaterial(new Color(0.42f, 0.62f, 0.78f), 0.2f, new Color(0.35f, 0.7f, 0.9f));
        var sail = MakeMaterial(new Color(0.9f, 0.86f, 0.74f));

        BuildArrivalDock(stone, timber, brass, hull, deck, rail, lantern, sail);
        BuildFloodedHall(wetStone, timber, brass, rail, lantern, water, stack);
        BuildPuzzleGallery(stone, timber, brass, rail, lantern, waystone);
        BuildWaterRecovery(wetStone);

        AddLabel("LabelDock", "Scene 1  Arrival Dock", new Vector3(0f, 3.8f, 10.4f));
        AddLabel("LabelHall", "Scene 2  Flooded Archive Hall", new Vector3(0f, 3.4f, -16f));
        AddLabel("LabelOrin", "Scene 3  Meet Orin", new Vector3(0f, 3.6f, -31.4f));
        AddLabel("LabelPuzzle", "Scene 4  Archive Lenses", new Vector3(0f, 3.8f, -44.2f));
        AddLabel("LabelWaystone", "Scene 5  Waystone / Twilight heading", new Vector3(0f, 4.2f, -56.4f));

        AddPracticePlaque(new Vector3(2.4f, 0f, 8.2f));
    }

    private void BuildArrivalDock(
        Material stone,
        Material timber,
        Material brass,
        Material hull,
        Material deck,
        Material rail,
        Material lantern,
        Material sail)
    {
        AddBox("DockFloor", new Vector3(0f, -0.2f, 4.2f), new Vector3(18.4f, 0.4f, 16.4f), stone);
        AddBox("DockRailLeft", new Vector3(-9.3f, 0.7f, 4.2f), new Vector3(0.18f, 1.4f, 16.4f), rail);
        AddBox("DockRailRight", new Vector3(9.3f, 0.7f, 4.2f), new Vector3(0.18f, 1.4f, 16.4f), rail);
        AddBox("DockRailBack", new Vector3(0f, 0.7f, 12.3f), new Vector3(18.6f, 1.4f, 0.18f), rail);

        AddBox("LanternHull", new Vector3(-5.6f, 1.15f, 5.4f), new Vector3(3.1f, 2.2f, 7.4f), hull);
        AddBox("LanternDeck", new Vector3(-5.6f, 2.32f, 5.4f), new Vector3(2.95f, 0.16f, 7.1f), deck);
        AddBox("LanternMast", new Vector3(-5.6f, 4.7f, 4.8f), new Vector3(0.16f, 4.2f, 0.16f), brass);
        AddVisualBox("LanternSail", new Vector3(-5.5f, 4.9f, 4.8f), new Vector3(0.08f, 2.4f, 2.2f), sail);
        AddBox("LanternGangplank", new Vector3(-3.15f, 0.55f, 5.4f), new Vector3(2.1f, 0.16f, 1.5f), timber);

        AddLantern("LanternDockA", new Vector3(-7.6f, 2.6f, 10.4f), lantern);
        AddLantern("LanternDockB", new Vector3(7.6f, 2.6f, 10.4f), lantern);
        AddLantern("LanternDockC", new Vector3(7.6f, 2.6f, -1.6f), lantern);

        AddWalk("DockToHall", new Vector3(0f, -0.15f, -6.4f), new Vector3(5.2f, 0.3f, 5.2f), timber);
        AddRails("DockToHall", 0f, -6.4f, 5.2f, 2.7f, rail);
    }

    private void BuildFloodedHall(
        Material wetStone,
        Material timber,
        Material brass,
        Material rail,
        Material lantern,
        Material water,
        Material stack)
    {
        AddVisualBox("HallWater", new Vector3(0f, -1.35f, -24.2f), new Vector3(22.4f, 0.18f, 28.4f), water);
        AddBox("HallWaterFloor", new Vector3(0f, -1.85f, -24.2f), new Vector3(22.4f, 0.3f, 28.4f), wetStone);

        AddWalk("HallWalkA", new Vector3(0f, -0.15f, -14.6f), new Vector3(4.6f, 0.3f, 11.2f), timber);
        AddRails("HallWalkA", 0f, -14.6f, 11.2f, 2.4f, rail);

        AddWalk("HallWalkB", new Vector3(0f, -0.15f, -26.4f), new Vector3(4.6f, 0.3f, 12.4f), timber);
        AddRails("HallWalkB", 0f, -26.4f, 12.4f, 2.4f, rail);

        AddBox("HallRampLeft", new Vector3(-4.6f, -0.95f, -20.4f), new Vector3(4.4f, 0.22f, 2.2f), wetStone);
        AddBox("HallRampRight", new Vector3(4.6f, -0.95f, -28.2f), new Vector3(4.4f, 0.22f, 2.2f), wetStone);

        AddVisualBox("StackA", new Vector3(-7.4f, 1.4f, -16.2f), new Vector3(1.6f, 2.8f, 3.4f), stack);
        AddVisualBox("StackB", new Vector3(7.4f, 1.5f, -18.8f), new Vector3(1.6f, 3.0f, 3.6f), stack);
        AddVisualBox("StackC", new Vector3(-7.6f, 1.3f, -27.4f), new Vector3(1.5f, 2.6f, 3.2f), stack);
        AddVisualBox("StackD", new Vector3(7.5f, 1.45f, -29.6f), new Vector3(1.5f, 2.9f, 3.4f), stack);

        AddWalk("OrinAlcove", new Vector3(0f, -0.15f, -33.6f), new Vector3(10.4f, 0.3f, 4.8f), timber);
        AddBox("OrinRailLeft", new Vector3(-5.3f, 0.7f, -33.6f), new Vector3(0.18f, 1.4f, 4.8f), rail);
        AddBox("OrinRailRight", new Vector3(5.3f, 0.7f, -33.6f), new Vector3(0.18f, 1.4f, 4.8f), rail);
        AddBox("OrinLectern", new Vector3(1.8f, 0.55f, -33.8f), new Vector3(0.9f, 1.1f, 0.7f), brass);

        AddStoryInteractable(
            "MeetOrin",
            new Vector3(0f, 0f, -33.4f),
            "Speak with Orin",
            "Orin looks up from the lectern.",
            brass,
            new Vector3(0.7f, 1.7f, 0.7f));
        AddStoryInteractable(
            "LorePlaqueStacks",
            new Vector3(-3.4f, 0f, -18.4f),
            "Read the stacks plaque",
            "A wet brass plaque names the drowned stacks.",
            brass,
            new Vector3(0.7f, 1.15f, 0.18f));
        AddStoryInteractable(
            "LorePlaqueBeacon",
            new Vector3(3.4f, 0f, -22.6f),
            "Read the beacon plaque",
            "A brass plaque describes the librarian’s lamp.",
            brass,
            new Vector3(0.7f, 1.15f, 0.18f));

        AddLantern("LanternHallA", new Vector3(-2.8f, 2.8f, -14.8f), lantern);
        AddLantern("LanternHallB", new Vector3(2.8f, 2.8f, -26.2f), lantern);
        AddLantern("LanternHallC", new Vector3(0f, 3.0f, -33.4f), lantern);
    }

    private void BuildPuzzleGallery(
        Material stone,
        Material timber,
        Material brass,
        Material rail,
        Material lantern,
        Material waystone)
    {
        AddWalk("GalleryWalk", new Vector3(0f, -0.15f, -38.4f), new Vector3(4.6f, 0.3f, 5.2f), timber);
        AddRails("GalleryWalk", 0f, -38.4f, 5.2f, 2.4f, rail);

        AddBox("GalleryFloor", new Vector3(0f, -0.2f, -48.6f), new Vector3(18.2f, 0.4f, 15.6f), stone);
        AddBox("GalleryRailLeft", new Vector3(-9.2f, 0.7f, -48.6f), new Vector3(0.18f, 1.4f, 15.6f), rail);
        AddBox("GalleryRailRight", new Vector3(9.2f, 0.7f, -48.6f), new Vector3(0.18f, 1.4f, 15.6f), rail);
        AddBox("GalleryRailFar", new Vector3(0f, 0.7f, -56.3f), new Vector3(18.4f, 1.4f, 0.18f), rail);

        AddWaystoneRing("WaystoneRingA", "Tide ring", "Tide", new Vector3(-4.6f, 1.35f, -46.2f), new Color(0.32f, 0.78f, 0.9f));
        AddWaystoneRing("WaystoneRingB", "Codex ring", "Codex", new Vector3(4.6f, 1.35f, -46.2f), new Color(0.92f, 0.78f, 0.38f));
        AddWaystoneRing("WaystoneRingC", "Waystone ring", "Waystone", new Vector3(0f, 1.35f, -53.4f), new Color(0.7f, 0.86f, 1f));

        AddArchiveLens("ArchiveLensA", new Vector3(-4.6f, 0f, -44.4f), 0, 1, "Tide ring");
        AddArchiveLens("ArchiveLensB", new Vector3(4.6f, 0f, -44.4f), 1, 2, "Codex ring");
        AddArchiveLens("ArchiveLensC", new Vector3(0f, 0f, -52.2f), 2, 0, "Waystone ring");

        AddStoryInteractable(
            "OrinHintLectern",
            new Vector3(6.4f, 0f, -48.8f),
            "Ask Orin for a hint",
            "Orin can offer a quiet hint if you want one.",
            brass,
            new Vector3(0.7f, 1.15f, 0.22f));
        AddStoryInteractable(
            "LorePlaqueWaystone",
            new Vector3(-6.4f, 0f, -48.8f),
            "Read the waystone plaque",
            "A plaque describes the sleeping waystone.",
            brass,
            new Vector3(0.7f, 1.15f, 0.18f));

        var stoneBody = AddBox("ArchiveWaystone", new Vector3(0f, 1.15f, -54.6f), new Vector3(1.4f, 2.3f, 1.4f), waystone);
        foreach (var child in stoneBody.GetChildren())
        {
            if (child is MeshInstance3D mesh)
            {
                mesh.Name = "Mesh";
            }
        }

        AddChild(new OmniLight3D
        {
            Name = "WaystoneGlow",
            Position = new Vector3(0f, 2.6f, -54.6f),
            LightColor = new Color(0.45f, 0.82f, 1f),
            LightEnergy = 0.35f,
            OmniRange = 8.5f
        });

        AddArchiveGate(brass);
        AddLantern("LanternGalleryA", new Vector3(-7.2f, 2.8f, -43.4f), lantern);
        AddLantern("LanternGalleryB", new Vector3(7.2f, 2.8f, -43.4f), lantern);
        AddLantern("LanternGalleryC", new Vector3(0f, 3.1f, -50.6f), lantern);

        AddStoryInteractable(
            "TwilightHeading",
            new Vector3(0f, 0f, -55.4f),
            "Read the Twilight heading",
            "The waystone points toward the Twilight Bazaar.",
            brass,
            new Vector3(0.85f, 1.2f, 0.4f));
    }

    private void BuildWaterRecovery(Material wetStone)
    {
        AddBox("WaterReturnRamp", new Vector3(0f, -0.95f, -10.6f), new Vector3(4.2f, 0.22f, 3.4f), wetStone);
    }

    private void AddArchiveLens(string name, Vector3 position, int target, int start, string ringName)
    {
        var lens = new ArchiveLens
        {
            Name = name,
            Position = position,
            TargetSymbol = target,
            StartSymbol = start,
            RingName = ringName,
            StoryEnabled = false
        };
        AddChild(lens);
    }

    private void AddWaystoneRing(string name, string title, string symbol, Vector3 position, Color color)
    {
        var ring = new Node3D { Name = name, Position = position };
        var material = new StandardMaterial3D
        {
            AlbedoColor = color,
            Metallic = 0.35f,
            Roughness = 0.28f,
            EmissionEnabled = true,
            Emission = color,
            EmissionEnergyMultiplier = 1.8f
        };
        ring.AddChild(new MeshInstance3D
        {
            Name = "Ring",
            Mesh = new TorusMesh { InnerRadius = 0.16f, OuterRadius = 0.34f },
            MaterialOverride = material,
            RotationDegrees = new Vector3(90f, 0f, 0f)
        });
        ring.AddChild(new Label3D
        {
            Name = "RingLabel",
            Text = $"{title}: {symbol}",
            Position = new Vector3(0f, 0.55f, 0f),
            FontSize = 22,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = color,
            OutlineSize = 8,
            OutlineModulate = new Color(0.08f, 0.1f, 0.1f)
        });
        AddChild(ring);
    }

    private void AddArchiveGate(Material material)
    {
        var gate = new StaticBody3D
        {
            Name = "ArchiveGate",
            Position = new Vector3(0f, 1.55f, -56.15f)
        };
        var size = new Vector3(3.6f, 3.1f, 0.22f);
        gate.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = material
        });
        gate.AddChild(new CollisionShape3D
        {
            Name = "Collision",
            Shape = new BoxShape3D { Size = size }
        });
        AddChild(gate);
        AddLabel("ArchiveGateLabel", "Archive gate", new Vector3(0f, 3.45f, -56.15f));
    }

    private void AddStoryInteractable(
        string name,
        Vector3 position,
        string prompt,
        string feedback,
        Material material,
        Vector3 size)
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
        body.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = new Vector3(0.7f, 1.15f, 0.18f) },
            MaterialOverride = material,
            Position = new Vector3(0f, 0.7f, 0f)
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = new Vector3(0.7f, 1.15f, 0.18f) },
            Position = new Vector3(0f, 0.7f, 0f)
        });
        plaque.AddChild(body);
        plaque.AddChild(new Label3D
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
        });
        AddChild(plaque);
    }

    private void AddWalk(string name, Vector3 position, Vector3 size, Material material)
    {
        AddBox(name, position, size, material);
    }

    private void AddRails(string prefix, float x, float z, float length, float halfWidth, Material rail)
    {
        AddBox(prefix + "RailLeft", new Vector3(x - halfWidth, 0.7f, z), new Vector3(0.18f, 1.4f, length), rail);
        AddBox(prefix + "RailRight", new Vector3(x + halfWidth, 0.7f, z), new Vector3(0.18f, 1.4f, length), rail);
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
        body.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = size }
        });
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

    private void AddLantern(string name, Vector3 position, Material material)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        body.AddChild(new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = 0.18f, BottomRadius = 0.18f, Height = 0.45f },
            MaterialOverride = material
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new CylinderShape3D { Radius = 0.18f, Height = 0.45f }
        });
        AddChild(body);
        AddChild(new OmniLight3D
        {
            Name = name + "Light",
            Position = position,
            LightColor = new Color(1f, 0.78f, 0.42f),
            LightEnergy = 2.2f,
            OmniRange = 7.2f
        });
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
