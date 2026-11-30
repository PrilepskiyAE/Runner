using UnityEngine;
public interface IRepositionStrategy
{
    bool ShouldReset(Vector3 currentPosition, Vector3 startPosition, float threshold);
    Vector3 CalculateResetPosition(Vector3 currentPosition, Vector3 startPosition, float threshold);
}

public class HorizontalRepositionStrategy : IRepositionStrategy
{
    public bool ShouldReset(Vector3 currentPosition, Vector3 startPosition, float threshold)
    {
        return currentPosition.x < startPosition.x - threshold;
    }

    public Vector3 CalculateResetPosition(Vector3 currentPosition, Vector3 startPosition, float threshold)
    {
        return new Vector3(startPosition.x, currentPosition.y, currentPosition.z);
    }
}