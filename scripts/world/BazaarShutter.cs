using System;
using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.World;

/// <summary>
/// Broker vault shutter. One interact press cycles the dial one step. No timing or dragging.
/// The shutter clicks when its lantern matches the paired stall ring.
/// </summary>
public partial class BazaarShutter : GreyboxInteractable
{
    public static readonly string[] SymbolNames = BazaarSymbols.Names;

    [Export] public int TargetSymbol { get; set; }
    [Export] public int StartSymbol { get; set; } = 1;
    [Export] public string RingName { get; set; } = "Stall ring";

    private Node3D? _dial;
    private Label3D? _symbolLabel;
    private MeshInstance3D? _dawnMesh;
    private MeshInstance3D? _duskMesh;
    private MeshInstance3D? _twilightMesh;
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

    public event Action<BazaarShutter>? Cycled;
    public event Action<BazaarShutter>? ShutterAligned;

    public override bool CanUse => InteractableRules.MooringCanUse(StoryEnabled, Aligned, _cycling);

    public override void _Ready()
    {
        Prompt = "Turn the broker shutter";
        Feedback = "The brass shutter turns one step.";
        InteractRange = 3.4f;
        TargetSymbol = Wrap(TargetSymbol);
        _currentSymbol = Wrap(StartSymbol);
        BuildVisuals();
        base._Ready();
        RefreshSymbolVisuals();
        GD.Print($"The Unbinding: {Name} starts on {CurrentSymbolName}, matching {RingName} needs {TargetSymbolName}.");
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
                ? $"{Name} is aligned. The shutter holds with a steady light."
                : Feedback;
        }

        CycleOnce();
        return Aligned
            ? $"The {CurrentSymbolName} clicks into place. {RingName} answers with light."
            : $"The shutter turns to {CurrentSymbolName}. Match it to {RingName}: {TargetSymbolName}.";
    }

    public void CycleOnce()
    {
        if (Aligned || _cycling)
        {
            return;
        }

        _cycling = true;
        _cycleSettle = 0.38f;
        _currentSymbol = BazaarSymbols.Next(_currentSymbol);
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
        if (BazaarSymbols.Matches(_currentSymbol, TargetSymbol))
        {
            Align();
        }
    }

    public static string SymbolName(int symbol)
    {
        return BazaarSymbols.Name(symbol);
    }

    private void Align()
    {
        if (Aligned)
        {
            return;
        }

        Aligned = true;
        Prompt = "Broker shutter aligned";
        if (_alignLight != null)
        {
            _alignLight.LightEnergy = 3.4f;
        }

        if (_dialMaterial != null)
        {
            _dialMaterial.EmissionEnabled = true;
            _dialMaterial.Emission = new Color(0.95f, 0.62f, 0.38f);
            _dialMaterial.EmissionEnergyMultiplier = 2.6f;
        }

        _chime?.Play();
        ShutterAligned?.Invoke(this);
        GD.Print($"The Unbinding: {Name} aligned on {TargetSymbolName}. The shutter chimes.");
    }

    private void BuildVisuals()
    {
        _dialMaterial = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.72f, 0.48f, 0.32f),
            Metallic = 0.42f,
            Roughness = 0.28f
        };
        var brass = new StandardMaterial3D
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
            MaterialOverride = brass,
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

        _dawnMesh = MakeSymbolMesh("DawnSymbol", new SphereMesh { Radius = 0.12f, Height = 0.24f }, new Color(0.98f, 0.78f, 0.38f), new Vector3(0f, 0.22f, 0.34f));
        _duskMesh = MakeSymbolMesh("DuskSymbol", new BoxMesh { Size = new Vector3(0.22f, 0.08f, 0.28f) }, new Color(0.72f, 0.38f, 0.62f), new Vector3(0.3f, 0.22f, -0.18f));
        _twilightMesh = MakeSymbolMesh("TwilightSymbol", new TorusMesh { InnerRadius = 0.08f, OuterRadius = 0.2f }, new Color(0.42f, 0.48f, 0.86f), new Vector3(-0.3f, 0.22f, -0.18f));
        _dial.AddChild(_dawnMesh);
        _dial.AddChild(_duskMesh);
        _dial.AddChild(_twilightMesh);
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
            Text = $"Match {RingName}",
            Position = new Vector3(0f, 1.72f, 0f),
            FontSize = 20,
            PixelSize = 0.0055f,
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            Modulate = new Color(0.98f, 0.86f, 0.7f),
            OutlineSize = 8,
            OutlineModulate = new Color(0.1f, 0.08f, 0.08f)
        });

        _alignLight = new OmniLight3D
        {
            Name = "AlignLight",
            Position = new Vector3(0f, 1.45f, 0f),
            LightColor = new Color(1f, 0.7f, 0.38f),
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
                ? new Color(1f, 0.82f, 0.52f)
                : new Color(1f, 0.93f, 0.78f);
        }

        SetSymbolGlow(_dawnMesh, _currentSymbol == 0);
        SetSymbolGlow(_duskMesh, _currentSymbol == 1);
        SetSymbolGlow(_twilightMesh, _currentSymbol == 2);
        Prompt = Aligned ? "Broker shutter aligned" : $"Turn the shutter  ·  now {CurrentSymbolName}";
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
            var wave = Mathf.Sin(t * 740f * Mathf.Tau) * 0.55f
                + Mathf.Sin(t * 1108f * Mathf.Tau) * 0.28f;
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
        return BazaarSymbols.Wrap(symbol);
    }
}
