using UnityEngine;

public class JumpingState : IPlayerState
{
    private readonly PlayerController player;

    public JumpingState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.PerformJump();
    }

    public void Update()
    {

    }

    public void HandleCollision(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            player.SwitchState(new RunningState(player));
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            player.SwitchState(new DeadState(player));
        }
    }

    public void Exit()
    {
        
    }
}
