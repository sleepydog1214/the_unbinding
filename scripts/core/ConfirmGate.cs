using System;

namespace TheUnbinding.Core;

/// <summary>
/// Single-press confirm gate used by Chapter 1 dialogue. A press is ignored until
/// the previous confirm is released and the short cooldown has elapsed.
/// </summary>
public sealed class ConfirmGate
{
    public const float DefaultCooldownSeconds = 0.4f;

    private readonly float _cooldownSeconds;
    private float _cooldown;
    private bool _awaitingRelease;

    public ConfirmGate(float cooldownSeconds = DefaultCooldownSeconds)
    {
        _cooldownSeconds = cooldownSeconds;
    }

    public float CooldownRemaining => _cooldown;
    public bool AwaitingRelease => _awaitingRelease;

    public void Tick(float dt)
    {
        _cooldown = Math.Max(0f, _cooldown - dt);
    }

    public void Arm()
    {
        _cooldown = _cooldownSeconds;
        _awaitingRelease = true;
    }

    /// <summary>
    /// Verify playback skips the human release wait so automated confirms can advance.
    /// </summary>
    public void ForceReady()
    {
        _awaitingRelease = false;
        _cooldown = 0f;
    }

    public bool TryConsume(bool held, bool justPressed)
    {
        if (_awaitingRelease)
        {
            if (!held)
            {
                _awaitingRelease = false;
            }

            return false;
        }

        if (_cooldown > 0f)
        {
            return false;
        }

        return justPressed;
    }
}
