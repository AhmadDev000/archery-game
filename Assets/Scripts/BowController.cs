using UnityEngine;

public class BowController : MonoBehaviour
{
    [Header("References")]
    public GameObject arrowPrefab;
    public Transform arrowSpawn;

    [Header("Shooting")]
    public float maxDragDistance = 3f;   // world units
    public float maxPower = 14f;         // arrow speed at full drag

    Vector3 dragStart;
    bool dragging;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (!GameManager.Instance.CanShoot) return;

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
        p.z = -cam.transform.position.z;
        return cam.ScreenToWorldPoint(p);
    }

    void Fire(Vector3 dir, float power)
    {
        GameManager.Instance.OnArrowFired();
        GameObject arrow = Instantiate(arrowPrefab, arrowSpawn.position, Quaternion.identity);
        arrow.transform.up = dir;
        arrow.GetComponent<Rigidbody>().velocity = dir * power;
    }
}