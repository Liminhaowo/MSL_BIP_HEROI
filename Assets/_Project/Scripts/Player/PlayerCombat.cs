using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combate")]
    public Animator animator;
    public Transform hitPoint;
    public Transform firePoint;
    public GameObject lightPulsePrefab;
    public LayerMask enemyLayers;
    public float meleeRadius = 0.8f;
    public int meleeDamage = 20;
    public float pulseCooldown = 2f;
    public float pulseSpeed = 18f;

    private InputAction attackAction;
    private InputAction pulseAction;
    private float nextPulseTime;
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        pulseAction = InputSystem.actions.FindAction("Pulse");

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (DialogueUI.Busy)
            return;

        if (attackAction != null && attackAction.WasPressedThisFrame())
        {
            if (animator != null)
                animator.SetTrigger(AttackHash);
            else
                DealMeleeDamage();
        }

        if (pulseAction != null && pulseAction.WasPressedThisFrame())
            FirePulse();
    }

    public void DealMeleeDamage()
    {
        if (hitPoint == null)
        {
            Debug.LogError("PlayerCombat precisa de HitPoint.", this);
            return;
        }

        Collider[] hits = Physics.OverlapSphere(hitPoint.position, meleeRadius, enemyLayers);
        HashSet<Health> damagedTargets = new HashSet<Health>();
        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health != null && damagedTargets.Add(health))
                health.TakeDamage(meleeDamage);
        }
    }

    private void FirePulse()
    {
        if (!QuestFlags.HasLightPulse)
            return;

        if (Time.time < nextPulseTime)
            return;

        if (firePoint == null || lightPulsePrefab == null)
        {
            Debug.LogError("PlayerCombat precisa de FirePoint e LightPulsePrefab.", this);
            return;
        }

        GameObject projectile = Instantiate(lightPulsePrefab, firePoint.position, firePoint.rotation);
        Rigidbody body = projectile.GetComponent<Rigidbody>();
        if (body == null)
        {
            Destroy(projectile);
            Debug.LogError("O prefab LightPulse precisa de Rigidbody.", lightPulsePrefab);
            return;
        }

        body.linearVelocity = firePoint.forward * pulseSpeed;
        nextPulseTime = Time.time + pulseCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        if (hitPoint == null)
            return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(hitPoint.position, meleeRadius);
    }
}
