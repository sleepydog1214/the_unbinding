using System;

namespace TheUnbinding.Core;

/// <summary>
/// Godot-free movement helpers used by the captain controller.
/// </summary>
public static class PlayerMotionMath
{
    public const float DefaultWalkSpeed = 5.5f;
    public const float DefaultSprintSpeed = 8.25f;
    public const float DefaultJumpVelocity = 4.6f;
    public const float DefaultFallRecoveryY = -10f;
    public const float VaultSeconds = 0.42f;
    public const float VaultArcHeight = 1.15f;
    public const float SafeGroundMinY = -1.2f;

    public static bool ToggleSprint(bool sprinting)
    {
        return !sprinting;
    }

    public static float Speed(bool sprinting, float walkSpeed = DefaultWalkSpeed, float sprintSpeed = DefaultSprintSpeed)
    {
        return sprinting ? sprintSpeed : walkSpeed;
    }

    public static float ClampPitchRadians(float pitchRadians, float minDegrees, float maxDegrees)
    {
        var min = DegreesToRadians(minDegrees);
        var max = DegreesToRadians(maxDegrees);
        return Math.Clamp(pitchRadians, min, max);
    }

    public static float SmoothStep(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    public static float VaultProgress(float elapsed, float duration = VaultSeconds)
    {
        if (duration <= 0f)
        {
            return 1f;
        }

        return Math.Clamp(elapsed / duration, 0f, 1f);
    }

    public static float VaultHeightOffset(float progress)
    {
        return MathF.Sin(Math.Clamp(progress, 0f, 1f) * MathF.PI) * VaultArcHeight;
    }

    /// <summary>
    /// Vertical speed while the story holds the captain. A plain dialogue lock lets a mid-air
    /// captain settle to the floor; a carried captain is moved by the scene director, so
    /// gravity must not fight the ride.
    /// </summary>
    public static float StoryLockedFallSpeed(float verticalVelocity, bool onFloor, bool carried, float gravity, float dt)
    {
        return onFloor || carried ? 0f : Math.Min(verticalVelocity, 0f) - gravity * dt;
    }

    public static bool ShouldRememberSafeGround(bool onFloor, float y)
    {
        return onFloor && y >= SafeGroundMinY;
    }

    public static bool ShouldRecoverFromFall(float y, float fallRecoveryY = DefaultFallRecoveryY)
    {
        return y < fallRecoveryY;
    }

    public static float DegreesToRadians(float degrees)
    {
        return degrees * (MathF.PI / 180f);
    }
}
