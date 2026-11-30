using UnityEngine;

[RequireComponent (typeof(BoxCollider))]
public class RepeatBackground : MonoBehaviour
{

   private Vector3 _startPosition;
   private float _repeatWidth;
   private IRepositionStrategy _repositionStrategy;
   private void Awake()
    {
        _startPosition = transform.position;
         BoxCollider boxCollider = GetComponent<BoxCollider>();
        _repeatWidth = boxCollider.size.x/2f;
        _repositionStrategy = new HorizontalRepositionStrategy();
    }

    // Update is called once per frame
    private void Update()
    {
        if (_repositionStrategy.ShouldReset(transform.position, _startPosition, _repeatWidth))
        {
            transform.position = _repositionStrategy.CalculateResetPosition(
                transform.position,
                _startPosition,
                _repeatWidth
            );
        }
    }

    public void SetStrategy(IRepositionStrategy repositionStrategy)
    {
        _repositionStrategy = repositionStrategy;
    }
}
