using Godot;

namespace TheUnbinding.World;

/// <summary>
/// Builds the Chapter 3 greybox: arrival dock, lantern-lit bazaar walkways, Vesper’s stall,
/// the broker vault, and the sleeping signal arch. Geometry stays open so the
/// third-person camera has room around the captain.
/// </summary>
public partial class TwilightBazaarLevel : Node3D
{
    public override void _Ready()
    {
        BuildBazaar();
    }

    private void BuildBazaar()
    {
        var stone = MakeMaterial(new Color(0.36f, 0.28f, 0.32f));
        var duskStone = MakeMaterial(new Color(0.28f, 0.22f, 0.3f));
        var timber = MakeMaterial(new Color(0.46f, 0.3f, 0.2f));
        var brass = MakeMaterial(new Color(0.74f, 0.56f, 0.24f), 0.35f);
        var lantern = MakeMaterial(new Color(1f, 0.78f, 0.38f), 0.1f, new Color(1f, 0.68f, 0.24f));
        var hull = MakeMaterial(new Color(0.62f, 0.48f, 0.28f), 0.4f);
        var deck = MakeMaterial(new Color(0.5f, 0.34f, 0.2f));
        var rail = MakeMaterial(new Color(0.32f, 0.24f, 0.28f));
        var stall = MakeMaterial(new Color(0.48f, 0.28f, 0.26f));
        var spice = MakeMaterial(new Color(0.72f, 0.42f, 0.22f));
        var arch = MakeMaterial(new Color(0.62f, 0.48f, 0.82f), 0.2f, new Color(0.7f, 0.52f, 0.95f));
        var sail = MakeMaterial(new Color(0.9f, 0.86f, 0.74f));
        var ruffian = MakeMaterial(new Color(0.28f, 0.22f, 0.24f));

        BuildArrivalDock(stone, timber, brass, hull, deck, rail, lantern, sail);
        BuildMarketWalk(duskStone, timber, brass, rail, lantern, stall, spice);
        BuildVaultLane(stone, timber, brass, rail, lantern, arch, ruffian, spice);
        BuildFallRecovery(duskStone);

        AddLabel("LabelDock", "Scene 1  Arrival Dock", new Vector3(0f, 3.8f, 10.4f));
        AddLabel("LabelMarket", "Scene 2  Bazaar Walkways", new Vector3(0f, 3.4f, -16f));
        AddLabel("LabelVesper", "Scene 3  Meet Vesper", new Vector3(0f, 3.6f, -31.4f));
        AddLabel("LabelVault", "Scene 4  Vault and Ruffians", new Vector3(0f, 3.8f, -44.2f));
        AddLabel("LabelArch", "Scene 5  Signal Arch / Glass Garden heading", new Vector3(0f, 4.2f, -56.4f));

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

        AddWalk("DockToMarket", new Vector3(0f, -0.15f, -6.4f), new Vector3(5.2f, 0.3f, 5.2f), timber);
        AddRails("DockToMarket", 0f, -6.4f, 5.2f, 2.7f, rail);
    }

    private void BuildMarketWalk(
        Material duskStone,
        Material timber,
        Material brass,
        Material rail,
        Material lantern,
        Material stall,
        Material spice)
    {
        AddBox("MarketFloor", new Vector3(0f, -1.85f, -24.2f), new Vector3(22.4f, 0.3f, 28.4f), duskStone);

        AddWalk("MarketWalkA", new Vector3(0f, -0.15f, -14.6f), new Vector3(4.6f, 0.3f, 11.2f), timber);
        AddRails("MarketWalkA", 0f, -14.6f, 11.2f, 2.4f, rail);

        AddWalk("MarketWalkB", new Vector3(0f, -0.15f, -26.4f), new Vector3(4.6f, 0.3f, 12.4f), timber);
        AddRails("MarketWalkB", 0f, -26.4f, 12.4f, 2.4f, rail);

        AddBox("MarketRampLeft", new Vector3(-4.6f, -0.95f, -20.4f), new Vector3(4.4f, 0.22f, 2.2f), duskStone);
        AddBox("MarketRampRight", new Vector3(4.6f, -0.95f, -28.2f), new Vector3(4.4f, 0.22f, 2.2f), duskStone);

        AddVisualBox("StallA", new Vector3(-7.4f, 1.4f, -16.2f), new Vector3(1.8f, 2.6f, 3.2f), stall);
        AddVisualBox("StallB", new Vector3(7.4f, 1.5f, -18.8f), new Vector3(1.8f, 2.8f, 3.4f), stall);
        AddVisualBox("StallC", new Vector3(-7.6f, 1.3f, -27.4f), new Vector3(1.7f, 2.4f, 3.0f), stall);
        AddVisualBox("StallD", new Vector3(7.5f, 1.45f, -29.6f), new Vector3(1.7f, 2.7f, 3.2f), stall);
        AddVisualBox("SpiceSackA", new Vector3(-5.4f, 0.35f, -17.6f), new Vector3(0.9f, 0.7f, 0.9f), spice);
        AddVisualBox("SpiceSackB", new Vector3(5.5f, 0.35f, -27.8f), new Vector3(0.9f, 0.7f, 0.9f), spice);

        AddWalk("VesperAlcove", new Vector3(0f, -0.15f, -33.6f), new Vector3(10.4f, 0.3f, 4.8f), timber);
        AddBox("VesperRailLeft", new Vector3(-5.3f, 0.7f, -33.6f), new Vector3(0.18f, 1.4f, 4.8f), rail);
        AddBox("VesperRailRight", new Vector3(5.3f, 0.7f, -33.6f), new Vector3(0.18f, 1.4f, 4.8f), rail);
        AddBox("VesperStall", new Vector3(1.8f, 0.55f, -33.8f), new Vector3(1.1f, 1.1f, 0.8f), brass);

        AddStoryInteractable(
            "MeetVesper",
            new Vector3(0f, 0f, -33.4f),
            "Speak with Vesper",
            "Vesper looks up from the shuttered stall.",
            brass,
            new Vector3(0.7f, 1.7f, 0.7f));
        AddStoryInteractable(
            "LorePlaqueStalls",
            new Vector3(-3.4f, 0f, -18.4f),
            "Read the stalls plaque",
            "A brass plaque names the lantern-lit stalls.",
            brass,
            new Vector3(0.7f, 1.15f, 0.18f));
        AddStoryInteractable(
            "LorePlaqueWatch",
            new Vector3(3.4f, 0f, -22.6f),
            "Read the night-watch plaque",
            "A brass plaque describes the bazaar night watch.",
            brass,
            new Vector3(0.7f, 1.15f, 0.18f));

        AddLantern("LanternMarketA", new Vector3(-2.8f, 2.8f, -14.8f), lantern);
        AddLantern("LanternMarketB", new Vector3(2.8f, 2.8f, -26.2f), lantern);
        AddLantern("LanternMarketC", new Vector3(0f, 3.0f, -33.4f), lantern);
    }

    private void BuildVaultLane(
        Material stone,
        Material timber,
        Material brass,
        Material rail,
        Material lantern,
        Material arch,
        Material ruffian,
        Material spice)
    {
        AddWalk("VaultWalk", new Vector3(0f, -0.15f, -38.4f), new Vector3(4.6f, 0.3f, 5.2f), timber);
        AddRails("VaultWalk", 0f, -38.4f, 5.2f, 2.4f, rail);

        AddBox("VaultFloor", new Vector3(0f, -0.2f, -48.6f), new Vector3(18.2f, 0.4f, 15.6f), stone);
        AddBox("VaultRailLeft", new Vector3(-9.2f, 0.7f, -48.6f), new Vector3(0.18f, 1.4f, 15.6f), rail);
        AddBox("VaultRailRight", new Vector3(9.2f, 0.7f, -48.6f), new Vector3(0.18f, 1.4f, 15.6f), rail);
        AddBox("VaultRailFar", new Vector3(0f, 0.7f, -56.3f), new Vector3(18.4f, 1.4f, 0.18f), rail);

        AddRuffian("RuffianA", new Vector3(-2.2f, 0f, -41.6f), ruffian);
        AddRuffian("RuffianB", new Vector3(0f, 0f, -42.2f), ruffian);
        AddRuffian("RuffianC", new Vector3(2.2f, 0f, -41.6f), ruffian);
        AddVisualBox("SpiceSackC", new Vector3(-4.8f, 0.35f, -42.4f), new Vector3(1.1f, 0.7f, 1.1f), spice);
        AddVisualBox("SpiceSackD", new Vector3(4.8f, 0.35f, -42.4f), new Vector3(1.1f, 0.7f, 1.1f), spice);

        AddStoryInteractable(
            "VesperFlourish",
            new Vector3(0f, 0f, -40.4f),
            "Call Vesper’s flourish",
            "Vesper can drive the ruffians off the vault lane.",
            brass,
            new Vector3(0.85f, 1.2f, 0.4f));

        AddStallRing("StallRingA", "Dawn ring", "Dawn", new Vector3(-4.6f, 1.35f, -46.2f), new Color(0.98f, 0.78f, 0.38f));
        AddStallRing("StallRingB", "Dusk ring", "Dusk", new Vector3(4.6f, 1.35f, -46.2f), new Color(0.78f, 0.42f, 0.68f));
        AddStallRing("StallRingC", "Twilight ring", "Twilight", new Vector3(0f, 1.35f, -53.4f), new Color(0.52f, 0.58f, 0.92f));

        AddBazaarShutter("BazaarShutterA", new Vector3(-4.6f, 0f, -44.4f), 0, 1, "Dawn ring");
        AddBazaarShutter("BazaarShutterB", new Vector3(4.6f, 0f, -44.4f), 1, 2, "Dusk ring");
        AddBazaarShutter("BazaarShutterC", new Vector3(0f, 0f, -52.2f), 2, 0, "Twilight ring");

        AddStoryInteractable(
            "OrinHintLectern",
            new Vector3(6.4f, 0f, -48.8f),
            "Ask Orin for a hint",
            "Orin can offer a quiet hint if you want one.",
            brass,
            new Vector3(0.7f, 1.15f, 0.22f));
        AddStoryInteractable(
            "LorePlaqueArch",
            new Vector3(-6.4f, 0f, -48.8f),
            "Read the signal-arch plaque",
            "A plaque describes the sleeping signal arch.",
            brass,
            new Vector3(0.7f, 1.15f, 0.18f));

        var archBody = AddBox("SignalArch", new Vector3(0f, 1.15f, -54.6f), new Vector3(1.4f, 2.3f, 1.4f), arch);
        foreach (var child in archBody.GetChildren())
        {
            if (child is MeshInstance3D mesh)
            {
                mesh.Name = "Mesh";
            }
        }

        AddChild(new OmniLight3D
        {
            Name = "ArchGlow",
            Position = new Vector3(0f, 2.6f, -54.6f),
            LightColor = new Color(0.78f, 0.58f, 1f),
            LightEnergy = 0.35f,
            OmniRange = 8.5f
        });

        AddVaultGate(brass);
        AddLantern("LanternVaultA", new Vector3(-7.2f, 2.8f, -43.4f), lantern);
        AddLantern("LanternVaultB", new Vector3(7.2f, 2.8f, -43.4f), lantern);
        AddLantern("LanternVaultC", new Vector3(0f, 3.1f, -50.6f), lantern);

        AddStoryInteractable(
            "GlassGardenHeading",
            new Vector3(0f, 0f, -55.4f),
            "Read the Glass Garden heading",
            "The signal arch points toward the Glass Garden.",
            brass,
            new Vector3(0.85f, 1.2f, 0.4f));
    }

    private void BuildFallRecovery(Material duskStone)
    {
        AddBox("MarketReturnRamp", new Vector3(0f, -0.95f, -10.6f), new Vector3(4.2f, 0.22f, 3.4f), duskStone);
    }

    private void AddBazaarShutter(string name, Vector3 position, int target, int start, string ringName)
    {
        var shutter = new BazaarShutter
        {
            Name = name,
            Position = position,
            TargetSymbol = target,
            StartSymbol = start,
            RingName = ringName,
            StoryEnabled = false
        };
        AddChild(shutter);
    }

    private void AddStallRing(string name, string title, string symbol, Vector3 position, Color color)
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

    private void AddRuffian(string name, Vector3 position, Material material)
    {
        var body = new StaticBody3D { Name = name, Position = position };
        body.AddChild(new MeshInstance3D
        {
            Name = "BodyMesh",
            Mesh = new CapsuleMesh { Radius = 0.28f, Height = 1.7f },
            MaterialOverride = material,
            Position = new Vector3(0f, 0.85f, 0f)
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.28f, Height = 1.7f },
            Position = new Vector3(0f, 0.85f, 0f)
        });
        body.AddChild(new Label3D
        {
            Name = "NameLabel",
            Text = "Bazaar ruffian",
            Position = new Vector3(0f, 2.05f, 0f),
            FontSize = 20,
            PixelSize = 0.005f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(0.92f, 0.78f, 0.7f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.1f, 0.08f, 0.08f)
        });
        AddChild(body);
    }

    private void AddVaultGate(Material material)
    {
        var gate = new StaticBody3D
        {
            Name = "VaultGate",
            Position = new Vector3(0f, 1.55f, -43.4f)
        };
        var size = new Vector3(4.4f, 3.1f, 0.22f);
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
        AddLabel("VaultGateLabel", "Broker vault gate", new Vector3(0f, 3.45f, -43.4f));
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
            LightColor = new Color(1f, 0.74f, 0.38f),
            LightEnergy = 2.4f,
            OmniRange = 7.4f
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
