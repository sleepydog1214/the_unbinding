using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class PlayerAndInputTests
{
    [Fact]
    public void Stick_deadzone_stays_generous()
    {
        Assert.Equal(0.28f, InputActions.StickDeadzone);
    }

    [Fact]
    public void Sprint_is_a_toggle_and_faster_than_walk()
    {
        Assert.False(PlayerMotionMath.ToggleSprint(true));
        Assert.True(PlayerMotionMath.ToggleSprint(false));
        Assert.Equal(PlayerMotionMath.DefaultWalkSpeed, PlayerMotionMath.Speed(false));
        Assert.Equal(PlayerMotionMath.DefaultSprintSpeed, PlayerMotionMath.Speed(true));
        Assert.True(PlayerMotionMath.DefaultSprintSpeed > PlayerMotionMath.DefaultWalkSpeed);
    }

    [Fact]
    public void Pitch_clamps_to_the_exported_look_limits()
    {
        var min = PlayerMotionMath.DegreesToRadians(-35f);
        var max = PlayerMotionMath.DegreesToRadians(50f);
        Assert.Equal(min, PlayerMotionMath.ClampPitchRadians(-10f, -35f, 50f));
        Assert.Equal(max, PlayerMotionMath.ClampPitchRadians(10f, -35f, 50f));
        Assert.Equal(0f, PlayerMotionMath.ClampPitchRadians(0f, -35f, 50f));
    }

    [Fact]
    public void Vault_eases_with_a_smooth_step_and_peaks_mid_arc()
    {
        Assert.Equal(0f, PlayerMotionMath.SmoothStep(0f));
        Assert.Equal(1f, PlayerMotionMath.SmoothStep(1f));
        Assert.Equal(0.5f, PlayerMotionMath.SmoothStep(0.5f), 3);
        Assert.Equal(0f, PlayerMotionMath.VaultHeightOffset(0f), 3);
        Assert.Equal(PlayerMotionMath.VaultArcHeight, PlayerMotionMath.VaultHeightOffset(0.5f), 3);
        Assert.Equal(1f, PlayerMotionMath.VaultProgress(1f, PlayerMotionMath.VaultSeconds));
        Assert.Equal(0.42f, PlayerMotionMath.VaultSeconds);
    }

    [Fact]
    public void Fall_recovery_only_remembers_safe_ground_and_recovers_below_the_limit()
    {
        Assert.True(PlayerMotionMath.ShouldRememberSafeGround(true, 0f));
        Assert.False(PlayerMotionMath.ShouldRememberSafeGround(false, 0f));
        Assert.False(PlayerMotionMath.ShouldRememberSafeGround(true, -1.3f));
        Assert.True(PlayerMotionMath.ShouldRecoverFromFall(-10.1f));
        Assert.False(PlayerMotionMath.ShouldRecoverFromFall(-9.9f));
    }

    [Fact]
    public void Story_lock_settles_a_mid_air_captain_but_never_fights_a_carried_one()
    {
        const float gravity = 9.8f;
        const float dt = 0.1f;

        Assert.Equal(-0.98f, PlayerMotionMath.StoryLockedFallSpeed(0f, false, false, gravity, dt), 3);
        Assert.Equal(-2.98f, PlayerMotionMath.StoryLockedFallSpeed(-2f, false, false, gravity, dt), 3);
        // A jump cut short by dialogue stops rising at once.
        Assert.Equal(-0.98f, PlayerMotionMath.StoryLockedFallSpeed(4.6f, false, false, gravity, dt), 3);
        Assert.Equal(0f, PlayerMotionMath.StoryLockedFallSpeed(-2f, true, false, gravity, dt));
        Assert.Equal(0f, PlayerMotionMath.StoryLockedFallSpeed(-2f, false, true, gravity, dt));
    }

    [Fact]
    public void Story_and_mooring_prompts_stay_quiet_until_enabled()
    {
        Assert.False(InteractableRules.StoryCanUse(false, false));
        Assert.False(InteractableRules.StoryCanUse(true, true));
        Assert.True(InteractableRules.StoryCanUse(true, false));
        Assert.False(InteractableRules.MooringCanUse(true, true, false));
        Assert.False(InteractableRules.MooringCanUse(true, false, true));
        Assert.True(InteractableRules.MooringCanUse(true, false, false));
    }

    [Fact]
    public void Dialogue_highlight_steps_once_per_axis_push()
    {
        Assert.False(ChoiceNavigation.AxisEngaged(0.2f));
        Assert.True(ChoiceNavigation.AxisEngaged(0.55f));
        Assert.Equal(1, ChoiceNavigation.Step(0, 3, 1f));
        Assert.Equal(2, ChoiceNavigation.Step(0, 3, -1f));
        Assert.Equal(0, ChoiceNavigation.Step(2, 3, 1f));
        Assert.Equal(0.8f, ChoiceNavigation.DominantVertical(0.2f, 0.8f));
        Assert.Equal(-0.9f, ChoiceNavigation.DominantVertical(-0.9f, 0.1f));
    }
}
