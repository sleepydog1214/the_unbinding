using System;

namespace TheUnbinding.Core;

/// <summary>
/// Godot-free third-person camera occlusion rules.
/// Walls and props pull the camera toward the captain; the player, companions, and triggers do not.
/// Pull-in is immediate so the lens never stays inside geometry. Ease-out stays slow and smooth.
/// </summary>
public static class CameraOcclusionMath
{
    public const float ProbeRadius = 0.22f;
    public const float CollisionMargin = 0.1f;
    public const float MinDistance = 0.18f;
    public const float ReframeDistance = 1.45f;
    public const float CloseCameraMinHeight = 0.42f;
    public const float EaseOutSpeed = 3.8f;
    public const float EaseOutDeadzone = 0.035f;
    public const float DefaultRestX = 0.35f;
    public const float DefaultRestY = 0.7f;
    public const float DefaultRestZ = 4.8f;
    public const float CatwalkRestX = 0.42f;
    public const float CatwalkRestY = 0.82f;
    public const float CatwalkRestZ = 6.15f;

    public static float RestDistance(float x, float y, float z)
    {
        return MathF.Sqrt(x * x + y * y + z * z);
    }

    public static float DefaultRestDistance()
    {
        return RestDistance(DefaultRestX, DefaultRestY, DefaultRestZ);
    }

    public static float CatwalkRestDistance()
    {
        return RestDistance(CatwalkRestX, CatwalkRestY, CatwalkRestZ);
    }

    /// <summary>
    /// Level geometry occludes. The captain, companions, areas, and marked ignores do not.
    /// </summary>
    public static bool ShouldOcclude(bool playerOwned, bool companion, bool areaOrTrigger, bool cameraIgnore)
    {
        return !playerOwned && !companion && !areaOrTrigger && !cameraIgnore;
    }

    public static bool ShouldReframe(float cameraDistance, float reframeDistance = ReframeDistance)
    {
        return cameraDistance < reframeDistance;
    }

    public static float CloseCameraHeight(float scaledY, float minHeight = CloseCameraMinHeight)
    {
        return MathF.Max(scaledY, minHeight);
    }

    public static float TargetDistance(
        float desiredDistance,
        bool obstructed,
        float hitDistance,
        float margin = CollisionMargin,
        float minDistance = MinDistance)
    {
        desiredDistance = MathF.Max(desiredDistance, 0f);
        var floor = MathF.Min(MathF.Max(minDistance, 0f), desiredDistance);
        if (!obstructed)
        {
            return desiredDistance;
        }

        var pulled = hitDistance - MathF.Max(margin, 0f);
        return Math.Clamp(pulled, floor, desiredDistance);
    }

    /// <summary>
    /// Pulls in at once so a wall cannot stay between the camera and the captain.
    /// Eases back out, and ignores tiny outward changes so a grazing wall does not jitter.
    /// </summary>
    public static float SmoothDistance(
        float current,
        float target,
        float dt,
        float easeOutSpeed = EaseOutSpeed,
        float easeOutDeadzone = EaseOutDeadzone)
    {
        current = MathF.Max(current, 0f);
        target = MathF.Max(target, 0f);

        if (target < current)
        {
            return target;
        }

        if (dt <= 0f)
        {
            return current;
        }

        if (target - current <= MathF.Max(easeOutDeadzone, 0f))
        {
            return current;
        }

        var blend = 1f - MathF.Exp(-MathF.Max(easeOutSpeed, 0f) * dt);
        return current + (target - current) * blend;
    }

    public static void LocalOffset(
        float restX,
        float restY,
        float restZ,
        float distance,
        out float x,
        out float y,
        out float z)
    {
        var rest = RestDistance(restX, restY, restZ);
        if (rest <= 0.0001f)
        {
            x = restX;
            y = restY;
            z = restZ;
            return;
        }

        var scale = Math.Clamp(distance, 0f, rest) / rest;
        x = restX * scale;
        y = restY * scale;
        z = restZ * scale;
    }
}
