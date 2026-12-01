using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class LightPulse : MonoBehaviour
{
    public int damage = 15;
    public float lifetime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger || other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null)
            return;

        Health health = other.GetComponentInParent<Health>();
        if (health != null)
            health.TakeDamage(damage);

        Destroy(gameObject);
    }
}
