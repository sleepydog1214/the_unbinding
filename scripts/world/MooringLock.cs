using System;
using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Bronze mooring winch. One interact press cycles the dial one step. No timing or dragging.
/// The lock clicks when its symbol matches the paired hull ring.
/// </summary>
public partial class MooringLock : GreyboxInteractable
{
    public static readonly string[] SymbolNames = MooringSymbols.Names;

    [Export] public int TargetSymbol { get; set; }
    [Export] public int StartSymbol { get; set; } = 1;
    [Export] public string HullRingName { get; set; } = "Hull ring";

    private Node3D? _dial;
    private Label3D? _symbolLabel;
    private MeshInstance3D? _starMesh;
    private MeshInstance3D? _waveMesh;
    private MeshInstance3D? _lanternMesh;
    private OmniLight3D? _alignLight;
    private StandardMaterial3D? _dialMaterial;
    private AudioStreamPlayer3D? _chime;
    private int _currentSymbol;
    private bool _cycling;
    private float _cycleSettle;

    public bool StoryEnabled { get; set; }
    public bool Aligned { get; private set; }
    public int CurrentSymbol => _currentSymbol;
    public string CurrentSymbolName => SymbolName(_currentSymbol);
    public string TargetSymbolName => SymbolName(TargetSymbol);

    public event Action<MooringLock>? Cycled;
    public event Action<MooringLock>? LockAligned;

    public override bool CanUse => InteractableRules.MooringCanUse(StoryEnabled, Aligned, _cycling);

    public override void _Ready()
    {
        Prompt = "Turn the mooring lock";
        Feedback = "The bronze dial turns one step.";
        InteractRange = 3.15f;
        TargetSymbol = Wrap(TargetSymbol);
        _currentSymbol = Wrap(StartSymbol);
        BuildVisuals();
        base._Ready();
        RefreshSymbolVisuals();
        GD.Print($"The Unbinding: {Name} starts on {CurrentSymbolName}, matching {HullRingName} needs {TargetSymbolName}.");
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_cycleSettle > 0f)
        {
            _cycleSettle -= (float)delta;
            if (_cycleSettle <= 0f)
            {
                _cycling = false;
            }
        }
    }

    public override string Interact()
    {
        if (!CanUse)
        {
            return Aligned
                ? $"{Name} is aligned. The lock holds with a steady light."
                : Feedback;
        }

        CycleOnce();
        return Aligned
            ? $"The {CurrentSymbolName} clicks into place. {HullRingName} answers with light."
            : $"The dial turns to {CurrentSymbolName}. Match it to {HullRingName}: {TargetSymbolName}.";
    }

    public void CycleOnce()
    {
        if (Aligned || _cycling)
        {
            return;
        }

        _cycling = true;
        _cycleSettle = 0.38f;
        _currentSymbol = MooringSymbols.Next(_currentSymbol);
        if (_dial != null)
        {
            var tween = CreateTween();
            tween.TweenProperty(_dial, "rotation_degrees:y", _dial.RotationDegrees.Y + 120f, 0.34f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.Out);
        }

        RefreshSymbolVisuals();
        Cycled?.Invoke(this);
        GD.Print($"The Unbinding: {Name} turned to {CurrentSymbolName}.");
        if (MooringSymbols.Matches(_currentSymbol, TargetSymbol))
        {
            Align();
        }
    }

    public static string SymbolName(int symbol)
    {
        return MooringSymbols.Name(symbol);
    }

    private void Align()
    {
        if (Aligned)
        {
            return;
        }

        Aligned = true;
        Prompt = "Mooring lock aligned";
        if (_alignLight != null)
        {
            _alignLight.LightEnergy = 3.4f;
        }

        if (_dialMaterial != null)
        {
            _dialMaterial.EmissionEnabled = true;
            _dialMaterial.Emission = new Color(1f, 0.78f, 0.32f);
            _dialMaterial.EmissionEnergyMultiplier = 2.6f;
        }

        _chime?.Play();
        LockAligned?.Invoke(this);
        GD.Print($"The Unbinding: {Name} aligned on {TargetSymbolName}. The lock chimes.");
    }

    private void BuildVisuals()
    {
        _dialMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.74f, 0.56f, 0.24f),
            Metallic = 0.55f,
            Roughness = 0.32f
        };
        var bronze = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.62f, 0.46f, 0.2f),
            Metallic = 0.48f,
            Roughness = 0.38f
        };

        var body = new StaticBody3D { Name = "Body" };
        body.AddChild(new MeshInstance3D
        {
            Name = "Mesh",
            Mesh = new CylinderMesh { TopRadius = 0.42f, BottomRadius = 0.48f, Height = 1.15f },
            MaterialOverride = bronze,
            Position = new Vector3(0f, 0.58f, 0f)
        });
        body.AddChild(new CollisionShape3D
        {
            Shape = new CylinderShape3D { Radius = 0.48f, Height = 1.15f },
            Position = new Vector3(0f, 0.58f, 0f)
        });
        AddChild(body);

        _dial = new Node3D
        {
            Name = "Dial",
            Position = new Vector3(0f, 1.28f, 0f),
            RotationDegrees = new Vector3(0f, _currentSymbol * 120f, 0f)
        };
        _dial.AddChild(new MeshInstance3D
        {
            Name = "DialMesh",
            Mesh = new CylinderMesh { TopRadius = 0.52f, BottomRadius = 0.52f, Height = 0.16f },
            MaterialOverride = _dialMaterial
        });

        _starMesh = MakeSymbolMesh("StarSymbol", MakeStarMesh(), new Color(1f, 0.9f, 0.42f), new Vector3(0f, 0.22f, 0.34f));
        _waveMesh = MakeSymbolMesh("WaveSymbol", new TorusMesh { InnerRadius = 0.08f, OuterRadius = 0.2f }, new Color(0.42f, 0.82f, 0.92f), new Vector3(0.3f, 0.22f, -0.18f));
        _lanternMesh = MakeSymbolMesh("LanternSymbol", new CylinderMesh { TopRadius = 0.1f, BottomRadius = 0.14f, Height = 0.28f }, new Color(1f, 0.7f, 0.28f), new Vector3(-0.3f, 0.22f, -0.18f));
        _dial.AddChild(_starMesh);
        _dial.AddChild(_waveMesh);
        _dial.AddChild(_lanternMesh);
        AddChild(_dial);

        _symbolLabel = new Label3D
        {
            Name = "SymbolLabel",
            Text = CurrentSymbolName,
            Position = new Vector3(0f, 2.05f, 0f),
            FontSize = 28,
            PixelSize = 0.007f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(1f, 0.93f, 0.78f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.12f, 0.1f, 0.08f)
        };
        AddChild(_symbolLabel);

        AddChild(new Label3D
        {
            Name = "MatchLabel",
            Text = $"Match {HullRingName}",
            Position = new Vector3(0f, 1.72f, 0f),
            FontSize = 20,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(0.78f, 0.94f, 0.92f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.08f, 0.1f, 0.1f)
        });

        _alignLight = new OmniLight3D
        {
            Name = "AlignLight",
            Position = new Vector3(0f, 1.45f, 0f),
            LightColor = new Color(1f, 0.78f, 0.38f),
            LightEnergy = 0.15f,
            OmniRange = 4.2f
        };
        AddChild(_alignLight);

        _chime = new AudioStreamPlayer3D
        {
            Name = "Chime",
            Stream = MakeChime(),
            MaxDistance = 18f,
            UnitSize = 4f
        };
        AddChild(_chime);
    }

    private void RefreshSymbolVisuals()
    {
        if (_symbolLabel != null)
        {
            _symbolLabel.Text = Aligned ? $"{CurrentSymbolName}  ·  aligned" : CurrentSymbolName;
            _symbolLabel.Modulate = Aligned
                ? new Color(1f, 0.86f, 0.42f)
                : new Color(1f, 0.93f, 0.78f);
        }

        SetSymbolGlow(_starMesh, _currentSymbol == 0);
        SetSymbolGlow(_waveMesh, _currentSymbol == 1);
        SetSymbolGlow(_lanternMesh, _currentSymbol == 2);
        Prompt = Aligned ? "Mooring lock aligned" : $"Turn the lock  ·  now {CurrentSymbolName}";
    }

    private static void SetSymbolGlow(MeshInstance3D? mesh, bool active)
    {
        if (mesh?.MaterialOverride is not StandardMaterial3D material)
        {
            return;
        }

        material.EmissionEnabled = true;
        material.EmissionEnergyMultiplier = active ? 2.8f : 0.35f;
        mesh.Scale = active ? new Vector3(1.25f, 1.25f, 1.25f) : Vector3.One;
    }

    private static MeshInstance3D MakeSymbolMesh(string name, Mesh mesh, Color color, Vector3 position)
    {
        return new MeshInstance3D
        {
            Name = name,
            Mesh = mesh,
            Position = position,
            MaterialOverride = new StandardMaterial3D
            {
                AlbedoColor = color,
                Metallic = 0.2f,
                Roughness = 0.35f,
                EmissionEnabled = true,
                Emission = color,
                EmissionEnergyMultiplier = 0.35f
            }
        };
    }

    private static ArrayMesh MakeStarMesh()
    {
        var mesh = new ArrayMesh();
        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        var verts = new Vector3[]
        {
            new(0f, 0.22f, 0f),
            new(0.08f, 0.06f, 0f),
            new(0.22f, 0.06f, 0f),
            new(0.11f, -0.04f, 0f),
            new(0.14f, -0.2f, 0f),
            new(0f, -0.1f, 0f),
            new(-0.14f, -0.2f, 0f),
            new(-0.11f, -0.04f, 0f),
            new(-0.22f, 0.06f, 0f),
            new(-0.08f, 0.06f, 0f)
        };
        var indices = new int[]
        {
            0, 1, 9,
            1, 2, 3,
            3, 4, 5,
            5, 6, 7,
            7, 8, 9,
            9, 1, 3,
            9, 3, 5,
            9, 5, 7
        };
        arrays[(int)Mesh.ArrayType.Vertex] = verts;
        arrays[(int)Mesh.ArrayType.Index] = indices;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    private static AudioStreamWav MakeChime()
    {
        const int sampleRate = 22050;
        const float seconds = 0.32f;
        var samples = (int)(sampleRate * seconds);
        var data = new byte[samples * 2];
        for (var i = 0; i < samples; i++)
        {
            var t = i / (float)sampleRate;
            var env = Mathf.Clamp(1f - t / seconds, 0f, 1f);
            var wave = Mathf.Sin(t * 784f * Mathf.Tau) * 0.55f
                + Mathf.Sin(t * 1174f * Mathf.Tau) * 0.28f;
            var sample = (short)(wave * env * 0.42f * short.MaxValue);
            data[i * 2] = (byte)(sample & 0xff);
            data[i * 2 + 1] = (byte)((sample >> 8) & 0xff);
        }

        return new AudioStreamWav
        {
            Data = data,
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = sampleRate,
            Stereo = false
        };
    }

    private static int Wrap(int symbol)
    {
        return MooringSymbols.Wrap(symbol);
    }
}
