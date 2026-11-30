using UnityEngine;
using static UnityEngine.Rendering.VolumeComponent;
using VContainer;

public class MoveLeft : MonoBehaviour
{
    [SerializeField] private float _speed = 10f;
    private PlayerController _playerController;

    private bool _isMoving = true;


    [Inject]
    public void Construct(PlayerController playerController)
    {
        Debug.Log(playerController);
        _playerController = playerController;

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
