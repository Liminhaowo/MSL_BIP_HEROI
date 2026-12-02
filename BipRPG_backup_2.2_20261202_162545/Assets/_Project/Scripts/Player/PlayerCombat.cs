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
    public float meleeCooldown = 0.35f;
    public float pulseCooldown = 0.5f;
    public float pulseSpeed = 18f;

    [Header("Raio de luz")]
    public int beamDamage = 60;
    public float beamCooldown = 3f;
    public float beamRange = 35f;
    public float beamDuration = 0.25f;
    public float beamWidth = 0.12f;
    public Material beamMaterial;

    private InputAction attackAction;
    private InputAction pulseAction;
    private InputAction meleeAction;
    private float nextPulseTime;
    private float nextMeleeTime;
    private float nextBeamTime;
    private bool resolvingMelee;
    private BipCamera aimCamera;
    private Health ownHealth;
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        pulseAction = InputSystem.actions.FindAction("Pulse");
        meleeAction = InputSystem.actions.FindAction("Melee");
        ownHealth = GetComponentInParent<Health>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (DialogueUI.Busy || (ownHealth != null && ownHealth.Current == 0))
            return;
        if (aimCamera == null && Camera.main != null)
            aimCamera = Camera.main.GetComponent<BipCamera>();
        if (aimCamera != null && (!aimCamera.CursorLocked || aimCamera.CapturedThisFrame))
            return;

        if (attackAction != null && attackAction.WasPressedThisFrame())
            FirePulse();
        if (pulseAction != null && pulseAction.WasPressedThisFrame())
            FireBeam();
        if (meleeAction != null && meleeAction.WasPressedThisFrame() && Time.time >= nextMeleeTime)
        {
            nextMeleeTime = Time.time + meleeCooldown;
            resolvingMelee = true;
            DealMeleeDamage();
            resolvingMelee = false;
            if (animator != null)
                animator.SetTrigger(AttackHash);
        }
    }

    public void DealMeleeDamage()
    {
        // O dano é aplicado no comando; eventos antigos não repetem o impacto.
        if (!resolvingMelee || hitPoint == null)
            return;
        Collider[] hits = Physics.OverlapSphere(hitPoint.position, meleeRadius, enemyLayers, QueryTriggerInteraction.Ignore);
        HashSet<Health> damagedTargets = new HashSet<Health>();
        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null || health == ownHealth || health.CompareTag("Player") || !damagedTargets.Add(health))
                continue;

            Vector3 origin = transform.position + Vector3.up * 0.9f;
            Vector3 target = hit.ClosestPoint(origin);
            Vector3 direction = target - origin;
            bool blocked = false;
            if (direction.sqrMagnitude > 0.0001f)
            {
                RaycastHit[] obstacles = Physics.RaycastAll(origin, direction.normalized, direction.magnitude,
                    ~0, QueryTriggerInteraction.Ignore);
                foreach (RaycastHit obstruction in obstacles)
                {
                    if (obstruction.collider.GetComponentInParent<PlayerMovement>() != null ||
                        obstruction.collider.GetComponentInParent<Health>() == health)
                        continue;
                    blocked = true;
                    break;
                }
            }
            if (blocked)
                continue;
            health.TakeDamage(meleeDamage);
        }
    }

    private void FirePulse()
    {
        if (!QuestFlags.HasLightPulse || Time.time < nextPulseTime)
            return;
        if (firePoint == null || lightPulsePrefab == null)
        {
            Debug.LogError("PlayerCombat precisa de FirePoint e LightPulsePrefab.", this);
            return;
        }

        Vector3 target = aimCamera != null ? aimCamera.AimPoint() : firePoint.position + firePoint.forward * 100f;
        FaceTarget(target);
        Vector3 desired = target - firePoint.position;
        Vector3 direction = desired.sqrMagnitude > 0.0001f ? desired.normalized : firePoint.forward;

        // Confere obstáculos entre o corpo e o ponto de disparo.
        Vector3 origin = transform.position + Vector3.up * 0.9f;
        Vector3 toMuzzle = firePoint.position - origin;
        Vector3 spawn = firePoint.position;
        if (toMuzzle.sqrMagnitude > 0.0001f)
        {
            RaycastHit[] hits = Physics.SphereCastAll(origin, 0.15f, toMuzzle.normalized,
                toMuzzle.magnitude, ~0, QueryTriggerInteraction.Ignore);
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.GetComponentInParent<PlayerMovement>() != null ||
                    hit.collider.GetComponentInParent<LightPulse>() != null)
                    continue;
                spawn = origin;
                break;
            }
        }

        GameObject projectile = Instantiate(lightPulsePrefab, spawn, Quaternion.LookRotation(direction));
        Rigidbody body = projectile.GetComponent<Rigidbody>();
        if (body == null)
        {
            Destroy(projectile);
            Debug.LogError("O prefab LightPulse precisa de Rigidbody.", lightPulsePrefab);
            return;
        }
        body.linearVelocity = direction * pulseSpeed;
        nextPulseTime = Time.time + Mathf.Max(0f, pulseCooldown);
    }

    private void FireBeam()
    {
        if (!QuestFlags.HasLightPulse || Time.time < nextBeamTime || firePoint == null)
            return;
        Vector3 target = aimCamera != null ? aimCamera.AimPoint() : firePoint.position + firePoint.forward * beamRange;
        FaceTarget(target);
        Vector3 desired = target - firePoint.position;
        Vector3 direction = desired.sqrMagnitude > 0.0001f ? desired.normalized : firePoint.forward;
        Vector3 origin = transform.position + Vector3.up * 0.9f;
        Vector3 toMuzzle = firePoint.position - origin;
        Vector3 start = firePoint.position;
        if (toMuzzle.sqrMagnitude > 0.0001f)
        {
            foreach (RaycastHit obstruction in Physics.SphereCastAll(origin, 0.15f, toMuzzle.normalized,
                         toMuzzle.magnitude, ~0, QueryTriggerInteraction.Ignore))
                if (obstruction.collider.GetComponentInParent<PlayerMovement>() == null &&
                    obstruction.collider.GetComponentInParent<LightPulse>() == null)
                {
                    start = origin;
                    break;
                }
        }

        float distance = Mathf.Max(0f, beamRange);
        RaycastHit[] hits = Physics.RaycastAll(start, direction, distance, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        Vector3 end = start + direction * distance;
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<PlayerMovement>() != null ||
                hit.collider.GetComponentInParent<LightPulse>() != null)
                continue;
            end = hit.point;
            Health health = hit.collider.GetComponentInParent<Health>();
            if (health != null && health != ownHealth && (enemyLayers.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                IStunnable stunnable = hit.collider.GetComponentInParent<IStunnable>();
                if (stunnable != null)
                    stunnable.TryStun();
                health.TakeDamage(beamDamage);
            }
            break;
        }

        GameObject visual = new GameObject("LightBeam");
        LineRenderer line = visual.AddComponent<LineRenderer>();
        Renderer pulseRenderer = lightPulsePrefab != null ? lightPulsePrefab.GetComponentInChildren<Renderer>() : null;
        line.sharedMaterial = beamMaterial != null ? beamMaterial : pulseRenderer != null ? pulseRenderer.sharedMaterial : null;
        line.startColor = line.endColor = Color.cyan;
        line.startWidth = line.endWidth = Mathf.Max(0.01f, beamWidth);
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        Destroy(visual, Mathf.Max(0.01f, beamDuration));
        nextBeamTime = Time.time + Mathf.Max(0f, beamCooldown);
    }

    private void FaceTarget(Vector3 target)
    {
        Vector3 direction = Vector3.ProjectOnPlane(target - transform.position, Vector3.up);
        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    private void OnDrawGizmosSelected()
    {
        if (hitPoint == null)
            return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(hitPoint.position, meleeRadius);
    }
}
