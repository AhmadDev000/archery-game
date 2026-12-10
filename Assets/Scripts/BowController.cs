using UnityEngine;

public class BowController : MonoBehaviour
{
    [Header("References")]
    public GameObject arrowPrefab;
    public Transform arrowSpawn;

    [Header("Shooting")]
    public float maxDragDistance = 3f;   // world units
    public float maxPower = 20f;         // arrow speed at full drag
    public int arrowsLeft = 5;

    Vector3 dragStart;
    bool dragging;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (arrowsLeft <= 0) return;

        if (Input.GetMouseButtonDown(0))
        {
            dragStart = GetWorldPoint();
            dragging = true;
        }

        if (dragging && Input.GetMouseButtonUp(0))
        {
            dragging = false;
            Vector3 dragVector = dragStart - GetWorldPoint(); // pull back = opposite direction
            float dragLength = Mathf.Min(dragVector.magnitude, maxDragDistance);

            // Ignore tiny accidental taps
            if (dragLength < 0.3f) return;

            Vector3 dir = dragVector.normalized;
            float power = (dragLength / maxDragDistance) * maxPower;
            Fire(dir, power);
        }
    }

    Vector3 GetWorldPoint()
    {
        Vector3 p = Input.mousePosition;
        p.z = -cam.transform.position.z; // distance from camera to the z=0 play plane
        return cam.ScreenToWorldPoint(p);
    }

    void Fire(Vector3 dir, float power)
    {
        arrowsLeft--;
        GameObject arrow = Instantiate(arrowPrefab, arrowSpawn.position, Quaternion.identity);
        arrow.transform.up = dir; // a cylinder's long axis is Y, so this points the arrow along its flight direction
        arrow.GetComponent<Rigidbody>().velocity = dir * power;
        Debug.Log("Fired! Arrows left: " + arrowsLeft);
    }
}