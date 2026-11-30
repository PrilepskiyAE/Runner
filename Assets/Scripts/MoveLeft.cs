using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private PlayerController _playerController;

    private bool _isMoving = true;
    private void Awake()
    {
        if (_playerController == null)
        {
            _playerController = FindFirstObjectByType<PlayerController>();
        }
    }

    private void OnEnable()
    {
        if (_playerController != null)
        {
            _playerController.OnDied += StopMovement;
        }
    }

    private void OnDisable()
    {
        if (_playerController != null)
        {
            _playerController.OnDied -= StopMovement;
        }
    }

    private void Update()
    {
        if (_isMoving)
        {
            transform.Translate(Vector3.left * (_speed * Time.deltaTime), Space.World);
        }
    }

    private void StopMovement()
    {
        _isMoving = false;
    }
}
