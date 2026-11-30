using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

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

    [Header("Связи")]
    [SerializeField] private PlayerController _playerController;

    private IObjectPool<Obstacle> _pool;
    private Coroutine _spawnCoroutine;

    private void Awake()
    {
        if (_playerController == null)
        {
            _playerController = FindFirstObjectByType<PlayerController>();
        }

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
        if (_playerController != null)
        {
            _playerController.OnDied += StopSpawning;
        }
    }

    private void OnDisable()
    {
        if (_playerController != null)
        {
            _playerController.OnDied -= StopSpawning;
        }
    }

    private void Start()
    {
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }


    private Obstacle CreateObstacle()
    {
        Obstacle obstacle = Instantiate(_obstaclePrefab, transform);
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
        Destroy(obstacle.gameObject);
    }

    public void ReturnObstacleToPool(Obstacle obstacle)
    {
        _pool.Release(obstacle);
    }



    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            _pool.Get();

            float randomInterval = Random.Range(_minSpawnDelay, _maxSpawnDelay);
            yield return new WaitForSeconds(randomInterval);
        }
    }

    private void StopSpawning()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }
}