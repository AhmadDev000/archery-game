using UnityEngine;

public class Target : MonoBehaviour
{
    // Radii of the rings (half of each ring's X scale)
    public float bullseyeRadius = 0.5f;
    public float middleRadius = 1f;

    public int GetPoints(Vector3 hitPoint)
    {
        Vector3 offset = hitPoint - transform.position;
        offset.x = 0;                       // ignore depth, only look at the face of the target
        float distance = offset.magnitude;

        if (distance <= bullseyeRadius) return 10;
        if (distance <= middleRadius) return 5;
        return 1;
    }
}