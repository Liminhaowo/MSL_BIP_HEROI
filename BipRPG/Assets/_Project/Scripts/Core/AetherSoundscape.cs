using UnityEngine;

public sealed class AetherSoundscape : MonoBehaviour
{
    public static AetherSoundscape Instance { get; private set; }
    [Header("Volumes")]
    [Range(0f, 1f)] public float effectsVolume = 0.22f;
    [Range(0f, 1f)] public float beamVolume = 0.09f;
    [Range(0f, 1f)] public float musicVolume = 0.11f;
    public float musicFadeSeconds = 1.5f;

    private AudioSource effects;
    private AudioSource beamSource;
    private AudioSource musicA, musicB, activeMusic, fadingMusic;
    private AudioClip confirmClip, moveClip, pulseClip, dashClip, stepClip, beamClip;
    private AudioClip hitClip, menuMusic, villageMusic, courtyardMusic, forgeMusic, bossMusic, bossPhaseTwoMusic, victoryMusic;
    private LightBeam beam;
    private PlayerMovement movement;
    private ChapterMenus menus;
    private BossController boss;
    private CharacterController controller;
    private float nextStep;
    private const int Rate = 22050;
    private const string VolumeKey = "BipRPG.MasterVolume";

    public void Initialize(Health player)
    {
        if (Instance != null && Instance != this) { enabled = false; return; }
        Instance = this;
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, AudioListener.volume);
        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.ignoreListenerPause = true;
        beamSource = gameObject.AddComponent<AudioSource>();
        beamSource.playOnAwake = false;
        beamSource.loop = true;
        beamSource.volume = beamVolume;
        if (player != null)
        {
            beam = player.GetComponentInChildren<LightBeam>();
            movement = player.GetComponent<PlayerMovement>();
            controller = player.GetComponent<CharacterController>();
        }
        confirmClip = Tone("Confirmação", 740f, 1040f, 0.11f);
        moveClip = Tone("Seleção", 510f, 610f, 0.06f);
        pulseClip = Tone("Pulso de luz", 950f, 430f, 0.12f);
        dashClip = Tone("Deslocamento", 280f, 810f, 0.18f);
        stepClip = Tone("Passo mecânico", 180f, 105f, 0.055f);
        beamClip = Tone("Canalização", 164f, 164f, 1f, true);
        beamSource.clip = beamClip;
        hitClip = Tone("Impacto", 320f, 115f, 0.1f);
        menuMusic = Music("Tema do menu", 110f, 0);
        villageMusic = Music("Vila Engrenagem", 98f, 1);
        courtyardMusic = Music("Pátio das Sentinelas", 82f, 2);
        forgeMusic = Music("Forja Carmesim", 73f, 3);
        bossMusic = Music("Imperador Rubro", 65f, 4);
        bossPhaseTwoMusic = Music("Fúria do Imperador", 69f, 4);
        victoryMusic = Music("Vitória", 130f, 5);
        musicA = CreateMusicSource();
        musicB = CreateMusicSource();
        Health.DamageApplied += OnDamage;
    }

    private AudioSource CreateMusicSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false; source.loop = true; source.ignoreListenerPause = true; source.volume = 0f;
        return source;
    }

    public static void SaveVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
    }
    public void Selection() => Play(moveClip);
    public void Confirm() => Play(confirmClip);
    public void Pulse() => Play(pulseClip);
    public void Dash() => Play(dashClip);
    private void Play(AudioClip clip)
    {
        if (effects != null && clip != null) effects.PlayOneShot(clip, effectsVolume);
    }

    private void LateUpdate()
    {
        UpdateMusic();
        bool active = beam != null && beam.isActiveAndEnabled && beam.IsChanneling &&
                      !ChapterMenus.BlocksGameplay && !DialogueUI.Busy && Time.timeScale > 0f && Application.isFocused;
        if (active && !beamSource.isPlaying) beamSource.Play();
        else if (!active && beamSource.isPlaying) beamSource.Stop();
        if (!ChapterMenus.BlocksGameplay && !DialogueUI.Busy && Time.timeScale > 0f && (movement == null || !movement.IsDashing) && controller != null &&
            controller.enabled && controller.isGrounded && Time.time >= nextStep)
        {
            Vector3 horizontal = Vector3.ProjectOnPlane(controller.velocity, Vector3.up);
            if (horizontal.sqrMagnitude > 0.36f)
            {
                Play(stepClip);
                nextStep = Time.time + (horizontal.magnitude > 7f ? 0.28f : 0.4f);
            }
        }
    }

    private void OnDamage(Health target, int amount, GameObject source)
    {
        if (amount > 0 && target != null) Play(hitClip);
    }

    private void UpdateMusic()
    {
        if (musicA == null || musicB == null) return;
        if (menus == null) menus = FindAnyObjectByType<ChapterMenus>();
        if (boss == null) boss = FindAnyObjectByType<BossController>();
        ChapterProgression chapter = ChapterProgression.Instance;
        AudioClip target = menuMusic;
        bool main = menus != null && menus.IsMainMenu;
        if (!main && chapter != null)
        {
            if (chapter.Stage == ChapterStage.ChapterCompleted || chapter.Stage == ChapterStage.VictorySequence) target = victoryMusic;
            else if (chapter.Stage == ChapterStage.BossEncounter && boss != null) target = boss.Phase >= 2 ? bossPhaseTwoMusic : bossMusic;
            else if (controller != null && controller.transform.position.z >= 68f) target = forgeMusic;
            else if (controller != null && controller.transform.position.z >= 35f) target = courtyardMusic;
            else target = villageMusic;
        }
        bool paused = ChapterMenus.BlocksGameplay && !main && chapter != null &&
                      chapter.Stage != ChapterStage.ChapterCompleted && chapter.Stage != ChapterStage.PlayerDefeated;
        float level = paused ? musicVolume * 0.18f : musicVolume;
        if (activeMusic == null || activeMusic.clip != target)
        {
            fadingMusic = activeMusic;
            activeMusic = activeMusic == musicA ? musicB : musicA;
            activeMusic.Stop(); activeMusic.clip = target; activeMusic.volume = 0f; activeMusic.Play();
        }
        float speed = Time.unscaledDeltaTime / Mathf.Max(0.1f, musicFadeSeconds);
        activeMusic.volume = Mathf.MoveTowards(activeMusic.volume, level, speed * Mathf.Max(0.01f, musicVolume));
        if (fadingMusic != null && fadingMusic != activeMusic)
        {
            fadingMusic.volume = Mathf.MoveTowards(fadingMusic.volume, 0f, speed * Mathf.Max(0.01f, musicVolume));
            if (fadingMusic.volume <= 0f) { fadingMusic.Stop(); fadingMusic = null; }
        }
    }

    private static AudioClip Music(string name, float root, int variant)
    {
        const int duration = 8;
        int count = Rate * duration;
        float[] samples = new float[count];
        int[] notes = variant == 5 ? new[] { 0, 4, 7, 12, 7, 4, 9, 12 } :
            variant >= 3 ? new[] { 0, 3, 7, 5, 0, 3, 10, 7 } : new[] { 0, 4, 7, 9, 7, 4, 2, 7 };
        int noteLength = Rate / 2;
        for (int i = 0; i < count; i++)
        {
            int note = (i / noteLength) % notes.Length;
            float local = (i % noteLength) / (float)noteLength;
            float envelope = Mathf.Sin(Mathf.PI * local);
            float frequency = root * Mathf.Pow(2f, notes[note] / 12f);
            float lead = Mathf.Sin(2f * Mathf.PI * frequency * i / Rate) * envelope * envelope;
            float drone = Mathf.Sin(2f * Mathf.PI * root * i / Rate) * 0.45f;
            samples[i] = (lead * 0.18f + drone * 0.13f) * 0.6f;
        }
        AudioClip clip = AudioClip.Create(name, count, 1, Rate, false); clip.SetData(samples, 0); return clip;
    }

    private static AudioClip Tone(string name, float startFrequency, float endFrequency, float seconds, bool loop = false)
    {
        int count = Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
        float[] samples = new float[count];
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / count;
            phase += 2f * Mathf.PI * Mathf.Lerp(startFrequency, endFrequency, t) / Rate;
            float envelope = loop ? 1f : Mathf.Sin(Mathf.PI * t) * (1f - 0.3f * t);
            samples[i] = (Mathf.Sin(phase) + 0.2f * Mathf.Sin(phase * 2f)) * envelope * 0.35f;
        }
        AudioClip clip = AudioClip.Create(name, count, 1, Rate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void OnDisable()
    {
        if (beamSource != null) beamSource.Stop();
        if (musicA != null) musicA.Stop();
        if (musicB != null) musicB.Stop();
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Health.DamageApplied -= OnDamage;
        foreach (AudioClip clip in new[] { confirmClip, moveClip, pulseClip, dashClip, stepClip, beamClip, hitClip,
                     menuMusic, villageMusic, courtyardMusic, forgeMusic, bossMusic, bossPhaseTwoMusic, victoryMusic })
            if (clip != null) Destroy(clip);
    }
}
