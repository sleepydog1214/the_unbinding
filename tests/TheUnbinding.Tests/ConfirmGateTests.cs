using TheUnbinding.Core;

namespace TheUnbinding.Tests;

public class ConfirmGateTests
{
    [Fact]
    public void First_press_is_accepted_when_the_gate_is_idle()
    {
        var gate = new ConfirmGate();
        Assert.True(gate.TryConsume(held: true, justPressed: true));
    }

    [Fact]
    public void Armed_gate_ignores_presses_until_release_and_cooldown()
    {
        var gate = new ConfirmGate();
        gate.Arm();
        Assert.True(gate.AwaitingRelease);
        Assert.False(gate.TryConsume(held: true, justPressed: true));

        gate.Tick(0.4f);
        Assert.False(gate.TryConsume(held: true, justPressed: false));
        Assert.True(gate.AwaitingRelease);

        Assert.False(gate.TryConsume(held: false, justPressed: false));
        Assert.False(gate.AwaitingRelease);
        Assert.True(gate.TryConsume(held: true, justPressed: true));
    }

    [Fact]
    public void Cooldown_blocks_a_second_press_even_after_release()
    {
        var gate = new ConfirmGate();
        gate.Arm();
        Assert.False(gate.TryConsume(held: false, justPressed: false));
        Assert.False(gate.TryConsume(held: true, justPressed: true));

        gate.Tick(0.39f);
        Assert.False(gate.TryConsume(held: true, justPressed: true));

        gate.Tick(0.02f);
        Assert.True(gate.TryConsume(held: true, justPressed: true));
    }

    [Fact]
    public void ForceReady_lets_verify_playback_advance_immediately()
    {
        var gate = new ConfirmGate();
        gate.Arm();
        gate.ForceReady();
        Assert.False(gate.AwaitingRelease);
        Assert.Equal(0f, gate.CooldownRemaining);
        Assert.True(gate.TryConsume(held: true, justPressed: true));
    }

    [Fact]
    public void Held_confirm_without_a_new_press_does_not_advance()
    {
        var gate = new ConfirmGate();
        Assert.False(gate.TryConsume(held: true, justPressed: false));
    }
}
