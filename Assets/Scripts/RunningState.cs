using UnityEngine;

public class RunningState : IPlayerState
{
    private readonly PlayerController player;

    public RunningState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.RunAnimationActive();
        player.SetRunningEffectsActive(true);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            player.SwitchState(new JumpingState(player));
        }
    }

    public void HandleCollision(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            player.SwitchState(new DeadState(player));
        }
    }

    public void Exit()
    {
        player.SetRunningEffectsActive(false);
    }
}
