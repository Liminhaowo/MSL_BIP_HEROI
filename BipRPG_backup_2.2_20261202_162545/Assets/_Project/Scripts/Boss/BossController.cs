using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health), typeof(NavMeshAgent))]
public class BossController : MonoBehaviour, IStunnable
{
    [Header("Referências")]
    public Animator animator;
    public Health health;
    public NavMeshAgent agent;
    public Transform player;
    public GameObject spikeMarkerPrefab;
    public GameObject sentinelPrefab;
    public GameObject corePrefab;
    public Transform[] summonPoints;

    [Header("Combate")]
    public float shieldRange = 4f;
    public float chargeRange = 10f;
    public float chargeSpeed = 14f;
    public float chargeCooldown = 4f;
    public float spikeCooldown = 6f;
    public int shieldDamage = 20;
    public int chargeDamage = 30;
    public int spikesDamage = 15;
    public int healthDamage = 10;

    [Header("Despertar")]
    public bool wakeUp;
    public float awakenTime = 1.5f;
    public float wakeDistance;
    public bool requireLightPulse;

    [Header("Ritmo dos ataques")]
    public float shieldWindup = 0.6f;
    public float shieldRecovery = 0.4f;
    public float chargeWindup = 0.7f;
    public float chargeDuration = 1.8f;
    public float chargeRecovery = 0.8f;
    public float summonDuration = 1f;
    public float roarDuration = 1.5f;

    public int Phase { get; private set; } = 1;
    public bool CanBeStunned { get; set; }
    public bool Summoned { get; set; }
    public float NextCharge { get; set; }
    public float NextSpikes { get; set; }
    public IState CurrentState => currentState;

    private IState currentState;
    private Health playerHealth;
    private bool deathStarted;
    public bool EncounterStarted => currentState != null && !(currentState is SleepState);
    private bool warnedNoNavMesh;
    private BossTelegraph telegraph;

    private static readonly int AwakenHash = Animator.StringToHash("Awaken");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int StrikeHash = Animator.StringToHash("Strike");
    private static readonly int ChargeHash = Animator.StringToHash("Charge");
    private static readonly int StunnedHash = Animator.StringToHash("Stunned");
    private static readonly int RoarHash = Animator.StringToHash("Roar");
    private static readonly int SlamHash = Animator.StringToHash("Slam");
    private static readonly int SummonHash = Animator.StringToHash("Summon");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    private void Awake()
    {
        if (health == null)
            health = GetComponent<Health>();
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
        telegraph = GetComponent<BossTelegraph>();
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (health != null)
        {
            health.OnChanged.AddListener(OnHealthChanged);
            health.OnDeath.AddListener(OnDeath);
        }
    }

    private void Start()
    {
        if (player != null)
        {
            playerHealth = player.GetComponentInParent<Health>();
            if (playerHealth == null)
                playerHealth = player.GetComponent<Health>();
        }

        NextCharge = Time.time;
        NextSpikes = Time.time;
        health.invulnerable = true;
    }

    private void Update()
    {
#if UNITY_EDITOR
        HandleDebugKeys();
#endif
        if (!agent.isOnNavMesh)
        {
            if (!warnedNoNavMesh)
            {
                Debug.LogWarning("O Imperador precisa de uma NavMesh assada na Forja.", this);
                warnedNoNavMesh = true;
            }
            return;
        }
        if (currentState == null)
            ChangeState(new SleepState(this));
        if (currentState is SleepState && wakeDistance > 0f && player != null &&
            (!requireLightPulse || QuestFlags.HasLightPulse) &&
            (player.position - transform.position).sqrMagnitude <= wakeDistance * wakeDistance)
            wakeUp = true;

        currentState.Tick();
        UpdateAnimation();
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnChanged.RemoveListener(OnHealthChanged);
            health.OnDeath.RemoveListener(OnDeath);
        }
    }

    public void ChangeState(IState nextState)
    {
        if (nextState == null || currentState == nextState)
            return;

        currentState?.Exit();
        currentState = nextState;
        Debug.Log($"Boss state: {currentState.GetType().Name}", this);
        currentState.Enter();
    }

    public void TryStun()
    {
        if (CanBeStunned && !deathStarted)
            ChangeState(new StunState(this));
    }

    public bool HitPlayer(int damage, float range)
    {
        float extraRadius = agent != null ? Mathf.Max(0f, agent.radius - 0.485f) : 0f;
        if (player == null || Vector3.Distance(transform.position, player.position) > range + extraRadius)
            return false;

        if (playerHealth == null)
        {
            playerHealth = player.GetComponentInParent<Health>();
            if (playerHealth == null)
                playerHealth = player.GetComponent<Health>();
        }

        if (playerHealth == null)
        {
            Debug.LogWarning("O Bip precisa de Health para receber dano do boss.", this);
            return false;
        }

        playerHealth.TakeDamage(damage);
        return true;
    }

    public void FacePlayer()
    {
        if (player == null)
            return;

        Vector3 direction = Vector3.ProjectOnPlane(player.position - transform.position, Vector3.up);
        if (direction.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(direction),
                (agent != null ? agent.angularSpeed : 360f) * Time.deltaTime);
    }

    public void SetTrigger(int triggerHash)
    {
        if (animator != null && HasAnimatorTrigger(triggerHash))
            animator.SetTrigger(triggerHash);
    }

    public void ShowTelegraph(bool charge)
    {
        if (telegraph != null)
            telegraph.Show(charge);
    }

    public void HideTelegraph()
    {
        if (telegraph != null)
            telegraph.Hide();
    }

    public void OnHealthChanged(int current, int maximum)
    {
        if (Phase == 1 && current > 0 && current <= maximum / 2 && !deathStarted)
        {
            Phase = 2;
            CanBeStunned = false;
            ChangeState(new RoarState(this));
        }
    }

    private void OnDeath()
    {
        if (deathStarted)
            return;

        deathStarted = true;
        CanBeStunned = false;
        ChangeState(new DeathState(this));
    }

    private bool HasAnimatorTrigger(int triggerHash)
    {
        if (animator == null)
            return false;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == triggerHash && parameter.type == AnimatorControllerParameterType.Trigger)
                return true;
        }
        return false;
    }

    private void UpdateAnimation()
    {
        if (animator == null || agent == null)
            return;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.nameHash == SpeedHash && parameter.type == AnimatorControllerParameterType.Float)
            {
                float speed = agent.speed > 0f ? agent.velocity.magnitude / agent.speed : 0f;
                animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
                return;
            }
        }
    }

#if UNITY_EDITOR
    private void HandleDebugKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.f1Key.wasPressedThisFrame)
            wakeUp = true;
        if (keyboard.f2Key.wasPressedThisFrame && health != null)
            health.TakeDamage(50);
        if (keyboard.f3Key.wasPressedThisFrame)
            TryStun();
    }
#endif
}
