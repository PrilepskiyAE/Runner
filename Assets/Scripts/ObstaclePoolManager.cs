using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using VContainer.Unity;

public class ObstaclePoolManager : MonoBehaviour
{
    [Header("Настройки спавна")]
    [SerializeField] private Obstacle _obstaclePrefab;
    [SerializeField] private Vector3 _spawnPosition = new Vector3(40f, 0f, 0f);
    [SerializeField] private float _minSpawnDelay = 1.5f;
    [SerializeField] private float _maxSpawnDelay = 3.0f;

    [Header("Параметры пула")]
    [SerializeField] private int _defaultCapacity = 5;
    [SerializeField] private int _maxPoolSize = 10;

    private PlayerController _playerController;

    private IObjectPool<Obstacle> _pool;
    private Coroutine _spawnCoroutine;
    private IObjectResolver _container; 
    private bool _isSpawning = true;

    [Inject]
    public void Construct(PlayerController playerController, IObjectResolver container) // <- ДОБАВЛЕН контейнер
    {
        _playerController = playerController;
        _container = container;

        SubscribeToDeath();    
    }

    private void Awake()
    {
      
        _pool = new ObjectPool<Obstacle>(
            createFunc: CreateObstacle,
            actionOnGet: OnGetObstacle,
            actionOnRelease: OnReleaseObstacle,
            actionOnDestroy: OnDestroyObstacle,
            collectionCheck: false,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxPoolSize
        );
    }

    private void OnEnable()
    {
        SubscribeToDeath();
    }

    private void OnDisable()
    {
        UnsubscribeFromDeath();
    }
    private void OnDestroy() 
    {
        UnsubscribeFromDeath();
        _pool?.Clear();
    }

    private void Start()
    {
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }


    private Obstacle CreateObstacle()
    {
        Obstacle obstacle = _container.Instantiate(_obstaclePrefab, transform);
        obstacle.Init(ReturnObstacleToPool);
        return obstacle;
    }

    private void OnGetObstacle(Obstacle obstacle)
    {
        obstacle.transform.position = _spawnPosition;
        obstacle.gameObject.SetActive(true);
    }

    private void OnReleaseObstacle(Obstacle obstacle)
    {
        obstacle.gameObject.SetActive(false);
    }

    private void OnDestroyObstacle(Obstacle obstacle)
    {
        if (obstacle != null)
        {
            Destroy(obstacle.gameObject);
        }
    }

    public void ReturnObstacleToPool(Obstacle obstacle)
    {
        _pool.Release(obstacle);
    }



    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(1.0f);

        while (_isSpawning)
        {
            _pool.Get();

            float randomInterval = Random.Range(_minSpawnDelay, _maxSpawnDelay);
            yield return new WaitForSeconds(randomInterval);
        }
    }

    private void StopSpawning()
    {
        _isSpawning = false;
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    private void SubscribeToDeath()
    {
        if (_playerController != null)
        {
            _playerController.OnDied -= StopSpawning;
            _playerController.OnDied += StopSpawning;
        }
    }

    private void UnsubscribeFromDeath()
    {
        if (_playerController != null)
        {
            _playerController.OnDied -= StopSpawning;
        }
    }


}