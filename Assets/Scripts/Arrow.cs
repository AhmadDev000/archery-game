using UnityEngine;

public class Arrow : MonoBehaviour
{
    Rigidbody rb;
    bool stuck;
    bool resolved;
    float lifeTime;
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
        if (stuck || resolved) return;

        lifeTime += Time.deltaTime;

        // Point the arrow along its direction of travel while flying
        if (rb.velocity.sqrMagnitude > 0.1f)
            transform.up = rb.velocity.normalized;

        // Arrow was lost (fell off the world or flew too long): count it as a miss
        if (transform.position.y < -5f || lifeTime > 10f)
        {
            resolved = true;
            GameManager.Instance.OnArrowResolved(0);
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (stuck || resolved) return;
        stuck = true;
        resolved = true;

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
            transform.position += dir * 0.3f;        // push it slightly into the target
            transform.SetParent(target.transform);   // stay attached to the target
            GameManager.Instance.OnArrowResolved(target.GetPoints(hitPoint));
        }
        else
        {
            GameManager.Instance.OnArrowResolved(0); // hit the ground: no points
        }
    }
}