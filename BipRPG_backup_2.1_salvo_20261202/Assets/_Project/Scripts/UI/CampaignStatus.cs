using TMPro;
using UnityEngine;

public sealed class CampaignStatus : MonoBehaviour
{
    [Header("Interface")]
    public TMP_Text message;
    public Health player;
    public BossController boss;
    public CanvasGroup bossBar;

    private void LateUpdate()
    {
        bool bossStarted = boss != null && boss.EncounterStarted;
        if (bossBar != null)
            bossBar.alpha = bossStarted && !QuestFlags.BossDefeated ? 1f : 0f;

        if (message == null)
            return;

        if (player != null && player.Current == 0)
            message.text = "Bip ficou sem energia.";
        else if (QuestFlags.BossDefeated)
            message.text = "Imperador Rubro derrotado!";
        else if (!QuestFlags.HasLightPulse)
            message.text = "Fale com Arcano Lumen na Vila.";
        else if (!bossStarted)
            message.text = "Pulso de Luz liberado. Siga para a Forja.";
        else if (boss.CanBeStunned)
            message.text = "Guarda baixa! Use o Pulso de Luz.";
        else if (boss.health != null && boss.health.invulnerable)
            message.text = "Imperador protegido. Aguarde uma abertura.";
        else
            message.text = string.Empty;
    }
}
