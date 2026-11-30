using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [Header("—цена")]
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private MoveLeft _backgroundMoveLeft;
    [SerializeField] private ObstaclePoolManager _poolManager;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(_playerController);
        builder.RegisterComponent(_backgroundMoveLeft);
        builder.RegisterComponent(_poolManager);
    }
}
