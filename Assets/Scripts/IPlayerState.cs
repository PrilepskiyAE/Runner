using UnityEngine;

public interface IPlayerState
{
    void Enter();
    void Update();
    void HandleCollision(Collision collision);
    void Exit();
}
