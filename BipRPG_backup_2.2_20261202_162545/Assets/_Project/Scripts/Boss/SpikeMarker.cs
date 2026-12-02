using System.Collections;
using UnityEngine;

public class SpikeMarker : MonoBehaviour
{
    public GameObject spikesVisual;
    public Transform player;
    public float warningDuration = 1f;
    public float activeDuration = 0.6f;
    public float damageRadius = 1.2f;
    public int damage = 15;

    private void Start()
    {
        if (spikesVisual != null)
            spikesVisual.SetActive(false);

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        StartCoroutine(ActivateSpikes());
    }

    private IEnumerator ActivateSpikes()
    {
        yield return new WaitForSeconds(warningDuration);

        if (spikesVisual != null)
            spikesVisual.SetActive(true);

        if (player != null && Vector3.Distance(transform.position, player.position) <= damageRadius)
        {
            Health playerHealth = player.GetComponentInParent<Health>();
            if (playerHealth == null)
                playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
        }

        yield return new WaitForSeconds(activeDuration);
        Destroy(gameObject);
    }
}
