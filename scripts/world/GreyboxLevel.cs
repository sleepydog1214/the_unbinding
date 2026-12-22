using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Builds a modest Chapter 1 greybox: Cloud-Port Alley, swaying catwalks, Berth Nine, and the Lantern helm.
/// Scene 5 adds the flight lane, planar gate, Chart Table, and distress beacon at runtime.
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
        var wool = MakeMaterial(new Color(0.86f, 0.82f, 0.72f));
        var cloud = MakeMaterial(new Color(0.78f, 0.8f, 0.86f, 0.55f));
        var sail = MakeMaterial(new Color(0.9f, 0.86f, 0.74f));
        var vine = MakeMaterial(new Color(0.22f, 0.42f, 0.28f));
        var glass = MakeMaterial(new Color(0.42f, 0.72f, 0.74f, 0.28f), 0.05f, new Color(0.35f, 0.78f, 0.8f));
        var deck = MakeMaterial(new Color(0.5f, 0.34f, 0.2f));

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

        BuildCatwalks(timber, rail, brass, wool, sail, lantern);
        BuildBerthNine(stone, timber, brass, hull, lantern, vine, glass, deck, sail);
        BuildClouds(cloud);

        AddLabel("LabelAlley", "Scene 1  Cloud-Port Alley", new Vector3(0f, 3.6f, 12.2f));
        AddLabel("LabelCatwalk", "Scene 2  Swaying Catwalks", new Vector3(0f, 2.8f, -16f));
        AddLabel("LabelCrane", "Cargo crane  ·  brass pulley", new Vector3(2.6f, 3.4f, -26.4f));
        AddLabel("LabelFork", "Zip-trolley    or    drawbridge", new Vector3(0f, 3.2f, -42.2f));
        AddLabel("LabelBerth", "Scene 3  Berth Nine / The Lantern", new Vector3(0f, 5.6f, -62.2f));

        // Harmless test interactable near spawn so the prompt can be checked without story beats.
        AddPracticePlaque(new Vector3(2.3f, 0f, 8.1f));
    }

    private void BuildCatwalks(Material timber, Material rail, Material brass, Material wool, Material sail, Material lantern)
    {
        // First span: crates and a small gap, all with forgiving rails.
        AddWalk("CatwalkA", new Vector3(0f, -0.15f, -16.55f), new Vector3(3.8f, 0.3f, 5.1f), timber);
        AddRails("CatwalkA", 0f, -16.55f, 5.1f, 2.0f, rail);
        AddVaultCrate("CrateA", new Vector3(0f, 0.38f, -16.4f), timber);

        AddWalk("CatwalkB", new Vector3(0f, -0.15f, -22.7f), new Vector3(3.8f, 0.3f, 3.4f), timber);
        AddRails("CatwalkB", 0f, -21.2f, 6.4f, 2.0f, rail);
        AddVaultCrate("CrateB", new Vector3(0f, 0.38f, -22.35f), timber);

        // Crane deck.
        AddWalk("CraneDeck", new Vector3(0f, -0.15f, -28.2f), new Vector3(7.2f, 0.3f, 7.8f), timber);
        AddRails("CraneDeck", 0f, -28.2f, 7.8f, 3.7f, rail);
        AddBox("CraneMast", new Vector3(2.7f, 2.4f, -26.2f), new Vector3(0.35f, 4.8f, 0.35f), brass);
        AddBox("CraneArm", new Vector3(1.1f, 4.55f, -26.2f), new Vector3(3.6f, 0.22f, 0.22f), brass);
        AddSailBoom(sail, brass);
        AddWoolBale("WoolBaleA", new Vector3(-3.55f, 0.45f, -29.6f), wool);
        AddWoolBale("WoolBaleB", new Vector3(3.55f, 0.45f, -29.6f), wool);
        AddStoryInteractable(
            "CranePulley",
            new Vector3(2.35f, 0f, -26.15f),
            "Swing the sail-boom",
            "The brass pulley turns. The sail-boom sweeps the scouts into the wool bales.",
            brass,
            new Vector3(0.55f, 1.15f, 0.55f));
        AddLantern("LanternCrane", new Vector3(-2.8f, 3.1f, -26.4f), lantern);

        // Span toward the fork.
        AddWalk("CatwalkC", new Vector3(0f, -0.15f, -36.35f), new Vector3(3.8f, 0.3f, 8.8f), timber);
        AddRails("CatwalkC", 0f, -36.35f, 8.8f, 2.0f, rail);
        AddVaultCrate("CrateC", new Vector3(0f, 0.38f, -35.4f), timber);

        // Fork plaza. Both routes stay open.
        AddWalk("ForkPlaza", new Vector3(0f, -0.15f, -43.4f), new Vector3(12.4f, 0.3f, 5.6f), timber);
        AddBox("ForkRailLeft", new Vector3(-6.3f, 0.7f, -43.4f), new Vector3(0.18f, 1.4f, 5.6f), rail);
        AddBox("ForkRailRight", new Vector3(6.3f, 0.7f, -43.4f), new Vector3(0.18f, 1.4f, 5.6f), rail);
        AddBox("ForkRailHarborLeft", new Vector3(-5.15f, 0.7f, -46.25f), new Vector3(2.1f, 1.4f, 0.18f), rail);
        AddBox("ForkRailHarborMid", new Vector3(0f, 0.7f, -46.25f), new Vector3(5.4f, 1.4f, 0.18f), rail);

        AddBox("TrolleyPost", new Vector3(-4.35f, 1.7f, -43.5f), new Vector3(0.28f, 3.4f, 0.28f), brass);
        AddBox("TrolleyCable", new Vector3(-4.15f, 3.35f, -52.4f), new Vector3(0.08f, 0.08f, 18.2f), brass);
        AddStoryInteractable(
            "ZipTrolley",
            new Vector3(-4.35f, 0f, -43.5f),
            "Ride the zip-trolley",
            "The brass trolley races the harbor gap and lands beside the gangplank.",
            brass,
            new Vector3(0.7f, 1.2f, 0.7f));

        AddWalk("DrawbridgeNearPier", new Vector3(4.15f, -0.15f, -47.7f), new Vector3(3.2f, 0.3f, 3.4f), timber);
        AddBox("DrawbridgeNearRailL", new Vector3(2.5f, 0.7f, -47.5f), new Vector3(0.18f, 1.4f, 2.6f), rail);
        AddBox("DrawbridgeNearRailR", new Vector3(5.8f, 0.7f, -47.5f), new Vector3(0.18f, 1.4f, 2.6f), rail);
        AddDrawbridge(timber, rail, brass);
        AddWalk("DrawbridgeFarPier", new Vector3(4.15f, -0.15f, -60.55f), new Vector3(3.6f, 0.3f, 4.0f), timber);
        AddBox("DrawbridgeFarRailL", new Vector3(2.3f, 0.7f, -60.55f), new Vector3(0.18f, 1.4f, 4.0f), rail);
        AddBox("DrawbridgeFarRailR", new Vector3(6.0f, 0.7f, -60.55f), new Vector3(0.18f, 1.4f, 4.0f), rail);
        AddStoryInteractable(
            "DrawbridgeWinch",
            new Vector3(5.35f, 0f, -47.35f),
            "Release the counterweight",
            "The counterweight drops. The drawbridge settles across the gap.",
            brass,
            new Vector3(0.6f, 1.2f, 0.6f));
        AddLantern("LanternFork", new Vector3(0f, 3.2f, -43.4f), lantern);
    }

    private void BuildBerthNine(
        Material stone,
        Material timber,
        Material brass,
        Material hull,
        Material lantern,
        Material vine,
        Material glass,
        Material deck,
        Material sail)
    {
        AddBox("BerthNine", new Vector3(0f, -0.2f, -66.6f), new Vector3(16.4f, 0.4f, 13.2f), stone);
        AddBox("BerthRailLeft", new Vector3(-8.3f, 0.7f, -66.6f), new Vector3(0.2f, 1.4f, 13.2f), timber);
        AddBox("BerthRailRight", new Vector3(8.3f, 0.7f, -66.6f), new Vector3(0.2f, 1.4f, 13.2f), timber);
        AddBox("BerthRailFar", new Vector3(0f, 0.7f, -73.1f), new Vector3(16.6f, 1.4f, 0.2f), timber);

        AddVisualBox("DomeRibLeft", new Vector3(-7.4f, 4.6f, -66.6f), new Vector3(0.18f, 7.4f, 12.4f), glass);
        AddVisualBox("DomeRibRight", new Vector3(7.4f, 4.6f, -66.6f), new Vector3(0.18f, 7.4f, 12.4f), glass);
        AddVisualBox("DomeCrown", new Vector3(0f, 8.3f, -66.6f), new Vector3(14.6f, 0.16f, 12.2f), glass);
        AddVisualBox("DomeNear", new Vector3(0f, 5.4f, -60.6f), new Vector3(14.8f, 5.2f, 0.12f), glass);
        AddVisualBox("VineA", new Vector3(-6.6f, 1.6f, -63.4f), new Vector3(0.22f, 3.1f, 0.22f), vine);
        AddVisualBox("VineB", new Vector3(6.8f, 1.8f, -69.4f), new Vector3(0.2f, 3.4f, 0.2f), vine);
        AddVisualBox("VineC", new Vector3(-5.9f, 2.2f, -70.6f), new Vector3(1.8f, 0.16f, 0.16f), vine);

        var hullBody = AddBox("LanternHull", new Vector3(0f, 1.25f, -67.7f), new Vector3(3.15f, 2.3f, 7.6f), hull);
        foreach (var child in hullBody.GetChildren())
        {
            if (child is MeshInstance3D hullMesh)
            {
                hullMesh.Name = "Mesh";
            }
        }
        AddBox("LanternDeck", new Vector3(0f, 2.46f, -67.7f), new Vector3(3.05f, 0.16f, 7.3f), deck);
        BuildWalkableBridge(brass, deck);
        AddBox("LanternMast", new Vector3(0f, 5.15f, -68.5f), new Vector3(0.18f, 4.4f, 0.18f), brass);
        AddVisualBox("LanternSail", new Vector3(0.08f, 5.35f, -68.5f), new Vector3(0.08f, 2.6f, 2.4f), sail);
        AddBox("DeckRailLeft", new Vector3(-1.52f, 2.95f, -67.7f), new Vector3(0.1f, 0.85f, 7.1f), timber);
        AddBox("DeckRailRight", new Vector3(1.52f, 2.95f, -67.7f), new Vector3(0.1f, 0.85f, 7.1f), timber);
        AddBox("DeckRailStern", new Vector3(0f, 2.95f, -71.25f), new Vector3(3.05f, 0.85f, 0.1f), timber);

        AddHullRing("HullRingA", "Port hull ring", "Star", new Vector3(-1.68f, 1.55f, -65.35f), new Color(1f, 0.9f, 0.42f));
        AddHullRing("HullRingB", "Starboard hull ring", "Wave", new Vector3(1.68f, 1.55f, -65.35f), new Color(0.42f, 0.82f, 0.92f));
        AddHullRing("HullRingC", "Stern hull ring", "Lantern", new Vector3(0f, 1.55f, -71.55f), new Color(1f, 0.7f, 0.28f));

        AddMooringLock("MooringLockA", new Vector3(-4.85f, 0f, -64.55f), 0, 1, "Port hull ring");
        AddMooringLock("MooringLockB", new Vector3(4.85f, 0f, -64.55f), 1, 2, "Starboard hull ring");
        AddMooringLock("MooringLockC", new Vector3(0f, 0f, -71.55f), 2, 0, "Stern hull ring");

        AddGangplank(timber, brass);
        AddStoryInteractable(
            "HintPlaque",
            new Vector3(6.35f, 0f, -62.85f),
            "Ask for a hint",
            "A quiet hint waits if you want one.",
            brass,
            new Vector3(0.7f, 1.15f, 0.22f));
        AddStoryInteractable(
            "DockmasterLog",
            new Vector3(-6.35f, 0f, -62.95f),
            "Read the dockmaster’s log",
            "The logbook rests on a brass stand.",
            timber,
            new Vector3(0.85f, 0.18f, 0.62f));
        AddStoryInteractable(
            "GangplankBoard",
            new Vector3(-1.55f, 0f, -63.15f),
            "Board The Lantern",
            "The gangplank is ready.",
            timber,
            new Vector3(0.7f, 0.9f, 0.7f));

        AddDeckLantern("DeckLantern1", new Vector3(-1.15f, 3.15f, -65.4f), lantern);
        AddDeckLantern("DeckLantern2", new Vector3(1.15f, 3.15f, -66.7f), lantern);
        AddDeckLantern("DeckLantern3", new Vector3(-1.15f, 3.15f, -68.3f), lantern);
        AddDeckLantern("DeckLantern4", new Vector3(1.15f, 3.15f, -69.8f), lantern);

        AddLantern("LanternBerthA", new Vector3(-6.4f, 3.1f, -63.2f), lantern);
        AddLantern("LanternBerthB", new Vector3(6.4f, 3.1f, -63.2f), lantern);
        var skylight = new OmniLight3D
        {
            Name = "BerthSkylight",
            Position = new Vector3(0f, 7.4f, -66.6f),
            LightColor = new Color(0.45f, 0.86f, 0.88f),
            LightEnergy = 1.7f,
            OmniRange = 16f
        };
        AddChild(skylight);
        AddLabel("CrewHatch", "Hatch below  ·  crew quarters", new Vector3(0f, 2.95f, -70.4f));
        AddLabel("LabelHelm", "Scene 4  Helm / Bramble", new Vector3(0f, 6.4f, -66.4f));
        BuildHelmAndAlcove(brass, timber);
    }

    private void BuildWalkableBridge(Material brass, Material deck)
    {
        // Hollow cabin so the compact bridge stays walkable in third person.
        AddBox("CabinWallLeft", new Vector3(-1.12f, 3.15f, -66.2f), new Vector3(0.12f, 1.25f, 2.7f), brass);
        AddBox("CabinWallRight", new Vector3(1.12f, 3.15f, -66.2f), new Vector3(0.12f, 1.25f, 2.7f), brass);
        // Leave a player-width doorway so the gangplank walk can reach the helm.
        AddBox("CabinWallBowPort", new Vector3(-0.81f, 3.15f, -64.92f), new Vector3(0.53f, 1.25f, 0.12f), brass);
        AddBox("CabinWallBowStarboard", new Vector3(0.81f, 3.15f, -64.92f), new Vector3(0.53f, 1.25f, 0.12f), brass);
        AddVisualBox("CabinFloorGlow", new Vector3(0f, 2.56f, -66.2f), new Vector3(1.9f, 0.02f, 2.4f), deck);
    }

    private void BuildHelmAndAlcove(Material brass, Material timber)
    {
        var helm = new StoryInteractable
        {
            Name = "HelmAstrolabe",
            Position = new Vector3(0f, 2.54f, -66.15f),
            Prompt = "Slot the compass key",
            Feedback = "The compass key settles into the astrolabe.",
            InteractRange = 4.8f,
            StoryEnabled = false
        };
        var pedestal = new StaticBody3D { Name = "Body" };
        pedestal.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new CylinderMesh { TopRadius = 0.28f, BottomRadius = 0.36f, Height = 0.95f },
            MaterialOverride = brass,
            Position = new Vector3(0f, 0.48f, 0f)
        });
        pedestal.AddChild(new CollisionShape3D
        {
            Shape = new CylinderShape3D { Radius = 0.36f, Height = 0.95f },
            Position = new Vector3(0f, 0.48f, 0f)
        });
        helm.AddChild(pedestal);
        helm.AddChild(new MeshInstance3D
        {
            Name = "AstrolabeSphere",
            Mesh = new SphereMesh { Radius = 0.22f, Height = 0.44f },
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = new Color(1f, 0.86f, 0.42f),
                Metallic = 0.35f,
                Roughness = 0.22f,
                EmissionEnabled = true,
                Emission = new Color(1f, 0.78f, 0.32f),
                EmissionEnergyMultiplier = 2.4f
            },
            Position = new Vector3(0f, 1.12f, 0f)
        });
        helm.AddChild(new Label3D
        {
            Name = "UseLabel",
            Text = "Astrolabe helm",
            Position = new Vector3(0f, 1.85f, 0f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(helm);

        var rings = new Node3D
        {
            Name = "StarRings",
            Position = new Vector3(0f, 3.72f, -66.15f)
        };
        var ringMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.95f, 0.78f, 0.32f),
            Metallic = 0.55f,
            Roughness = 0.24f,
            EmissionEnabled = true,
            Emission = new Color(1f, 0.8f, 0.35f),
            EmissionEnergyMultiplier = 1.1f
        };
        rings.AddChild(MakeRing("RingA", 0.38f, 0.48f, ringMaterial, new Vector3(70f, 0f, 0f)));
        rings.AddChild(MakeRing("RingB", 0.5f, 0.6f, ringMaterial, new Vector3(15f, 40f, 20f)));
        rings.AddChild(MakeRing("RingC", 0.62f, 0.72f, ringMaterial, new Vector3(-25f, -30f, 55f)));
        AddChild(rings);

        AddChild(new OmniLight3D
        {
            Name = "AstrolabeGlow",
            Position = new Vector3(0f, 3.7f, -66.15f),
            LightColor = new Color(1f, 0.78f, 0.38f),
            LightEnergy = 0.55f,
            OmniRange = 6.5f
        });

        var alcove = new Node3D
        {
            Name = "BrambleAlcove",
            Position = new Vector3(1.18f, 2.54f, -67.55f)
        };
        alcove.AddChild(new MeshInstance3D
        {
            Name = "AlcoveFrame",
            Mesh = new BoxMesh { Size = new Vector3(0.18f, 2.15f, 0.95f) },
            MaterialOverride = timber,
            Position = new Vector3(0.22f, 1.08f, 0f)
        });
        var door = new StaticBody3D
        {
            Name = "AlcoveDoor",
            Position = new Vector3(0f, 1.05f, 0f)
        };
        door.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = new Vector3(0.12f, 2.05f, 0.82f) },
            MaterialOverride = brass
        });
        door.AddChild(new CollisionShape3D
        {
            Name = "Collision",
            Shape = new BoxShape3D { Size = new Vector3(0.12f, 2.05f, 0.82f) }
        });
        alcove.AddChild(door);
        alcove.AddChild(new Label3D
        {
            Name = "AlcoveLabel",
            Text = "Alcove",
            Position = new Vector3(-0.15f, 2.28f, 0f),
            FontSize = 22,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(alcove);

        var repel = new StoryInteractable
        {
            Name = "RearRailRepel",
            Position = new Vector3(0f, 2.54f, -70.85f),
            Prompt = "Repel the boarders",
            Feedback = "Bramble raises the pulse-shield.",
            InteractRange = 5.2f,
            StoryEnabled = false
        };
        var railBody = new StaticBody3D { Name = "Body" };
        railBody.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = new Vector3(1.4f, 0.85f, 0.18f) },
            MaterialOverride = brass,
            Position = new Vector3(0f, 0.42f, 0f)
        });
        railBody.AddChild(new CollisionShape3D
        {
            Shape = new BoxShape3D { Size = new Vector3(1.4f, 0.85f, 0.18f) },
            Position = new Vector3(0f, 0.42f, 0f)
        });
        repel.AddChild(railBody);
        repel.AddChild(new Label3D
        {
            Name = "UseLabel",
            Text = "Rear rail",
            Position = new Vector3(0f, 1.25f, 0f),
            FontSize = 24,
            PixelSize = 0.006f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        });
        AddChild(repel);
    }

    private static MeshInstance3D MakeRing(string name, float inner, float outer, Material material, Vector3 rotation)
    {
        return new MeshInstance3D
        {
            Name = name,
            Mesh = new TorusMesh { InnerRadius = inner, OuterRadius = outer },
            MaterialOverride = material,
            RotationDegrees = rotation
        };
    }

    private void AddMooringLock(string name, Vector3 position, int target, int start, string ringName)
    {
        var mooring = new MooringLock
        {
            Name = name,
            Position = position,
            TargetSymbol = target,
            StartSymbol = start,
            HullRingName = ringName,
            StoryEnabled = false
        };
        AddChild(mooring);
    }

    private void AddHullRing(string name, string title, string symbol, Vector3 position, Color color)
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

    private void AddGangplank(Material timber, Material brass)
    {
        var plank = new Node3D
        {
            Name = "Gangplank",
            Position = new Vector3(-1.55f, 0.1f, -63.05f)
        };
        AddChild(plank);

        var ramp = new StaticBody3D
        {
            Name = "GangplankRamp",
            Position = new Vector3(-0.85f, 1.28f, -64.28f),
            RotationDegrees = new Vector3(38f, 18f, 0f),
            CollisionLayer = 0,
            CollisionMask = 0
        };
        var rampSize = new Vector3(1.75f, 0.16f, 3.45f);
        ramp.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = rampSize },
            MaterialOverride = timber,
            Visible = false
        });
        ramp.AddChild(new CollisionShape3D
        {
            Name = "Collision",
            Shape = new BoxShape3D { Size = rampSize },
            Disabled = true
        });
        AddChild(ramp);

        AddBox("GangplankBarrier", new Vector3(-1.55f, 0.85f, -63.35f), new Vector3(1.9f, 1.5f, 0.18f), brass);
    }

    private void AddDeckLantern(string name, Vector3 position, Material material)
    {
        var dormant = material is StandardMaterial3D source
            ? (StandardMaterial3D)source.Duplicate()
            : MakeMaterial(new Color(1f, 0.82f, 0.42f), 0.1f);
        dormant.EmissionEnabled = true;
        dormant.Emission = new Color(1f, 0.72f, 0.28f);
        dormant.EmissionEnergyMultiplier = 0f;
        AddChild(new MeshInstance3D
        {
            Name = name,
            Mesh = new CylinderMesh { TopRadius = 0.12f, BottomRadius = 0.14f, Height = 0.38f },
            MaterialOverride = dormant,
            Position = position
        });
        AddChild(new OmniLight3D
        {
            Name = name + "Light",
            Position = position,
            LightColor = new Color(1f, 0.74f, 0.34f),
            LightEnergy = 0f,
            OmniRange = 5.4f
        });
    }

    private void BuildClouds(Material cloud)
    {
        AddVisualBox("CloudA", new Vector3(-8f, -16f, -28f), new Vector3(18f, 1.4f, 22f), cloud);
        AddVisualBox("CloudB", new Vector3(10f, -17.5f, -48f), new Vector3(20f, 1.6f, 24f), cloud);
        AddVisualBox("CloudC", new Vector3(-4f, -15.5f, -64f), new Vector3(22f, 1.5f, 18f), cloud);
    }

    private void AddSailBoom(Material sail, Material brass)
    {
        var boom = new Node3D
        {
            Name = "SailBoom",
            Position = new Vector3(0f, 1.55f, -27.7f)
        };
        var body = new StaticBody3D { Name = "Body" };
        var size = new Vector3(5.6f, 0.28f, 1.35f);
        body.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = sail
        });
        body.AddChild(new CollisionShape3D
        {
            Name = "Collision",
            Shape = new BoxShape3D { Size = size }
        });
        body.AddChild(new MeshInstance3D
        {
            Name = "Yard",
            Mesh = new BoxMesh { Size = new Vector3(5.8f, 0.12f, 0.12f) },
            MaterialOverride = brass,
            Position = new Vector3(0f, 0.22f, 0f)
        });
        boom.AddChild(body);
        AddChild(boom);
    }

    private void AddDrawbridge(Material timber, Material rail, Material brass)
    {
        var bridge = new Node3D
        {
            Name = "Drawbridge",
            Position = new Vector3(4.15f, -0.14f, -49.15f),
            RotationDegrees = new Vector3(72f, 0f, 0f)
        };
        var plank = new StaticBody3D { Name = "Plank" };
        var size = new Vector3(3.0f, 0.28f, 10.2f);
        plank.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new BoxMesh { Size = size },
            MaterialOverride = timber,
            Position = new Vector3(0f, 0f, -5.1f)
        });
        plank.AddChild(new CollisionShape3D
        {
            Name = "Collision",
            Shape = new BoxShape3D { Size = size },
            Position = new Vector3(0f, 0f, -5.1f)
        });
        plank.AddChild(new MeshInstance3D
        {
            Name = "RailL",
            Mesh = new BoxMesh { Size = new Vector3(0.16f, 1.2f, 10.2f) },
            MaterialOverride = rail,
            Position = new Vector3(-1.55f, 0.7f, -5.1f)
        });
        plank.AddChild(new MeshInstance3D
        {
            Name = "RailR",
            Mesh = new BoxMesh { Size = new Vector3(0.16f, 1.2f, 10.2f) },
            MaterialOverride = rail,
            Position = new Vector3(1.55f, 0.7f, -5.1f)
        });
        plank.AddChild(new CollisionShape3D
        {
            Name = "RailCollisionL",
            Shape = new BoxShape3D { Size = new Vector3(0.16f, 1.2f, 10.2f) },
            Position = new Vector3(-1.55f, 0.7f, -5.1f)
        });
        plank.AddChild(new CollisionShape3D
        {
            Name = "RailCollisionR",
            Shape = new BoxShape3D { Size = new Vector3(0.16f, 1.2f, 10.2f) },
            Position = new Vector3(1.55f, 0.7f, -5.1f)
        });
        bridge.AddChild(plank);
        AddChild(bridge);

        AddCylinder("DrawbridgeWeight", new Vector3(5.35f, 1.55f, -47.35f), 0.28f, 0.7f, brass);
    }

    private void AddVaultCrate(string name, Vector3 position, Material material)
    {
        var size = new Vector3(2.2f, 0.76f, 1.15f);
        var body = AddBox(name, position, size, material);
        body.AddToGroup("vaultable");
    }

    private void AddWoolBale(string name, Vector3 position, Material material)
    {
        AddVisualBox(name, position, new Vector3(1.5f, 0.9f, 1.7f), material);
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
