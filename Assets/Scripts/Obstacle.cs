using UnityEngine;
using System;
public class Obstacle : MonoBehaviour
{
    [SerializeField] private float _leftBound = -15f;
    private Action<Obstacle> _returnToPoolAction;

    public void Init(Action<Obstacle> returnToPoolAction)
    {
        _returnToPoolAction = returnToPoolAction;
    }
    private void Update()
    {
        if (transform.position.x < _leftBound)
        {
            _returnToPoolAction?.Invoke(this);
        }
    }
}
