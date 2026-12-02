using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class LightPulse : MonoBehaviour
{
    [Header("Projétil")]
    public int damage = 15;
    public float lifetime = 3f;
    private bool hit;
    private Vector3 previousPosition;
    private float radius;

    private void Start()
    {
        previousPosition = transform.position;
        radius = GetComponent<SphereCollider>().radius *
                 Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z);
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Impact(other);
    }

    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        Vector3 travel = position - previousPosition;
        if (!hit && travel.sqrMagnitude > 0.000001f)
        {
            RaycastHit[] hits = Physics.SphereCastAll(previousPosition, radius, travel.normalized,
                travel.magnitude, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit candidate in hits)
            {
                Impact(candidate.collider);
                if (hit)
                    break;
            }
        }
        previousPosition = position;
    }

    private void Impact(Collider other)
    {
        if (hit || other.isTrigger || other.CompareTag("Player") ||
            other.GetComponentInParent<PlayerMovement>() != null ||
            other.GetComponentInParent<LightPulse>() != null)
            return;
        hit = true;

        IStunnable stunnable = other.GetComponentInParent<IStunnable>();
        if (stunnable != null)
            stunnable.TryStun();

        Health health = other.GetComponentInParent<Health>();
        if (health != null)
            health.TakeDamage(damage);

        Destroy(gameObject);
    }
}
