using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class CameraOcclusionMathTests
{
    [Fact]
    public void Level_geometry_occludes_while_player_companions_and_triggers_do_not()
    {
        Assert.True(CameraOcclusionMath.ShouldOcclude(false, false, false, false));
        Assert.False(CameraOcclusionMath.ShouldOcclude(true, false, false, false));
        Assert.False(CameraOcclusionMath.ShouldOcclude(false, true, false, false));
        Assert.False(CameraOcclusionMath.ShouldOcclude(false, false, true, false));
        Assert.False(CameraOcclusionMath.ShouldOcclude(false, false, false, true));
    }

    [Fact]
    public void Unobstructed_camera_keeps_the_desired_rest_distance()
    {
        var desired = CameraOcclusionMath.DefaultRestDistance();
        Assert.Equal(desired, CameraOcclusionMath.TargetDistance(desired, false, 1.2f), 3);
        Assert.True(desired > 4.8f);
        Assert.True(CameraOcclusionMath.CatwalkRestDistance() > desired);
    }

    [Fact]
    public void A_wall_hit_pulls_the_camera_in_front_of_the_geometry_with_a_short_minimum()
    {
        var desired = CameraOcclusionMath.DefaultRestDistance();
        var pulled = CameraOcclusionMath.TargetDistance(desired, true, 2.4f);
        Assert.Equal(2.4f - CameraOcclusionMath.CollisionMargin, pulled, 3);

        var closeWall = CameraOcclusionMath.TargetDistance(desired, true, 0.35f);
        Assert.Equal(0.35f - CameraOcclusionMath.CollisionMargin, closeWall, 3);
        Assert.True(closeWall < 0.35f);
        Assert.True(CameraOcclusionMath.MinDistance < 0.35f);

        var crushed = CameraOcclusionMath.TargetDistance(desired, true, 0.05f);
        Assert.Equal(CameraOcclusionMath.MinDistance, crushed, 3);

        var beyondRest = CameraOcclusionMath.TargetDistance(desired, true, desired + 1f);
        Assert.Equal(desired, beyondRest, 3);
    }

    [Fact]
    public void Pull_in_is_immediate_while_ease_out_stays_slow_and_ignores_tiny_jitter()
    {
        const float dt = 1f / 60f;
        Assert.Equal(2.0f, CameraOcclusionMath.SmoothDistance(4.8f, 2.0f, dt), 3);
        Assert.Equal(2.0f, CameraOcclusionMath.SmoothDistance(4.8f, 2.0f, 0f), 3);

        var eased = CameraOcclusionMath.SmoothDistance(2.0f, 4.8f, dt);
        Assert.True(eased > 2.0f);
        Assert.True(eased < 4.8f);
        Assert.True(eased - 2.0f < 0.4f);

        var held = CameraOcclusionMath.SmoothDistance(4.8f, 4.8f + CameraOcclusionMath.EaseOutDeadzone * 0.5f, dt);
        Assert.Equal(4.8f, held, 3);
        Assert.Equal(2.0f, CameraOcclusionMath.SmoothDistance(2.0f, 4.8f, 0f), 3);
    }

    [Fact]
    public void Close_camera_keeps_enough_height_to_reframe_the_captain()
    {
        Assert.True(CameraOcclusionMath.ShouldReframe(0.5f));
        Assert.False(CameraOcclusionMath.ShouldReframe(CameraOcclusionMath.DefaultRestDistance()));
        Assert.Equal(CameraOcclusionMath.CloseCameraMinHeight, CameraOcclusionMath.CloseCameraHeight(0.08f), 3);
        Assert.Equal(0.7f, CameraOcclusionMath.CloseCameraHeight(0.7f), 3);
    }

    [Fact]
    public void Pulled_in_camera_stays_on_the_rest_offset_ray()
    {
        CameraOcclusionMath.LocalOffset(
            CameraOcclusionMath.DefaultRestX,
            CameraOcclusionMath.DefaultRestY,
            CameraOcclusionMath.DefaultRestZ,
            CameraOcclusionMath.DefaultRestDistance(),
            out var fullX,
            out var fullY,
            out var fullZ);
        Assert.Equal(CameraOcclusionMath.DefaultRestX, fullX, 3);
        Assert.Equal(CameraOcclusionMath.DefaultRestY, fullY, 3);
        Assert.Equal(CameraOcclusionMath.DefaultRestZ, fullZ, 3);

        var half = CameraOcclusionMath.DefaultRestDistance() * 0.5f;
        CameraOcclusionMath.LocalOffset(
            CameraOcclusionMath.DefaultRestX,
            CameraOcclusionMath.DefaultRestY,
            CameraOcclusionMath.DefaultRestZ,
            half,
            out var midX,
            out var midY,
            out var midZ);
        Assert.Equal(CameraOcclusionMath.DefaultRestX * 0.5f, midX, 3);
        Assert.Equal(CameraOcclusionMath.DefaultRestY * 0.5f, midY, 3);
        Assert.Equal(CameraOcclusionMath.DefaultRestZ * 0.5f, midZ, 3);
        Assert.Equal(half, CameraOcclusionMath.RestDistance(midX, midY, midZ), 3);
    }
}
