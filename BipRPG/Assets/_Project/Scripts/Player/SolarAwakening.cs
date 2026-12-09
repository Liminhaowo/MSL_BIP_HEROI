using UnityEngine;

[RequireComponent(typeof(Health))]
public sealed class SolarAwakening : MonoBehaviour
{
    [Header("Despertar Solar")]
    [Range(0f, 1f)] public float healthThreshold = 0.5f;
    public int pulseDamage = 25;
    public bool Active { get; private set; }
    private Health health;
    private LineRenderer aura;
    private void Awake()
    {
        health = GetComponent<Health>();
        health.OnChanged.AddListener(OnHealthChanged);
    }
    private void OnHealthChanged(int current, int maximum) { Refresh(); }
    public void Refresh()
    {
        bool active = ChapterProgression.Instance != null && ChapterProgression.Instance.SolarUnlocked &&
                      health.Current > 0 && health.Current <= health.maxHealth * healthThreshold;
        if (active == Active) return;
        Active = active;
        if (active && ChapterStatistics.Instance != null) ChapterStatistics.Instance.SolarActivated();
        if (active && ChapterProgression.Instance != null) ChapterProgression.Instance.AnnounceSolar();
        if (active && aura == null)
        {
            GameObject effect = new GameObject("Aura Solar");
            effect.transform.SetParent(transform, false);
            aura = effect.AddComponent<LineRenderer>();
            PlayerCombat combat = GetComponentInChildren<PlayerCombat>();
            Renderer source = combat != null && combat.lightPulsePrefab != null ? combat.lightPulsePrefab.GetComponentInChildren<Renderer>() : null;
            if (source != null) aura.sharedMaterial = source.sharedMaterial;
            aura.useWorldSpace = true;
            aura.loop = true;
            aura.positionCount = 32;
            aura.startWidth = aura.endWidth = 0.06f;
            aura.startColor = aura.endColor = new Color(1f, 0.7f, 0.1f, 0.8f);
        }
        if (aura != null) aura.enabled = active;
    }
    private void LateUpdate()
    {
        if (!Active || aura == null) return;
        for (int i = 0; i < aura.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / aura.positionCount;
            aura.SetPosition(i, transform.position + new Vector3(Mathf.Cos(angle) * 0.8f, 0.15f, Mathf.Sin(angle) * 0.8f));
        }
    }
    private void OnDestroy() { if (health != null) health.OnChanged.RemoveListener(OnHealthChanged); }
}
