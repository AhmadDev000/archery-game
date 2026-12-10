using UnityEngine;

public class Arrow : MonoBehaviour
{
    Rigidbody rb;
    bool stuck;
    Vector3 lastVelocity;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (!stuck) lastVelocity = rb.velocity;
    }

    void Update()
    {
        // Point the arrow along its direction of travel while flying
        if (!stuck && rb.velocity.sqrMagnitude > 0.1f)
            transform.up = rb.velocity.normalized;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (stuck) return;
        stuck = true;

        Vector3 dir = lastVelocity.normalized;
        Vector3 hitPoint = collision.GetContact(0).point;

        // Freeze the arrow in place
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        GetComponent<Collider>().enabled = false;

        Target target = collision.collider.GetComponentInParent<Target>();
        if (target != null)
        {
            transform.position += dir * 0.3f;          // push it slightly into the target
            transform.SetParent(target.transform);     // stay attached to the target
            GameManager.Instance.AddScore(target.GetPoints(hitPoint));
        }
        else
        {
            GameManager.Instance.AddScore(0);          // hit the ground: stuck there, no points
        }
    }
}