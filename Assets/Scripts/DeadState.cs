using UnityEngine;

public class DeadState : IPlayerState
{
    private readonly PlayerController player;

    public DeadState(PlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.PerformDeath();
    }

    public void Update()
    {
    }

    public void HandleCollision(Collision collision)
    {
    }

    public void Exit()
    {
    }
}
