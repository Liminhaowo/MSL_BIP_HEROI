using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }
    public static bool Busy => (Instance != null && Instance.panel != null && Instance.panel.activeSelf) ||
                              (Instance != null && Time.frameCount <= Instance.busyThroughFrame);

    [Header("Interface")]
    public GameObject panel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI lineText;
    public PlayerMovement playerMovement;

    private InputAction interactAction;
    private DialogueData activeDialogue;
    private List<string> activeLines;
    private bool chapterConversation;
    private int lineIndex;
    private int busyThroughFrame = -1;
    private int openedFrame = -1;
    private Transform activeSpeaker;

    public bool IsConversationWith(Transform speaker)
    {
        return speaker != null && activeSpeaker == speaker && panel != null && panel.activeInHierarchy;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Há mais de um DialogueUI ativo na cena.", this);
            enabled = false;
            return;
        }

        Instance = this;
        interactAction = InputSystem.actions.FindAction("Interact");

        if (panel != null)
            panel.SetActive(false);
    }

    private void Update()
    {
        if (ChapterMenus.BlocksGameplay || ChapterMenus.JustClosed || panel == null || !panel.activeSelf || Time.frameCount <= openedFrame)
            return;

        if (interactAction != null && interactAction.WasPressedThisFrame())
            Advance();
    }

    public void Open(DialogueData dialogue, Transform speaker = null)
    {
        if (dialogue == null || dialogue.lines == null || dialogue.lines.Count == 0)
        {
            Debug.LogError("O diálogo não tem falas configuradas.", this);
            return;
        }

        if (panel == null || nameText == null || lineText == null)
        {
            Debug.LogError("DialogueUI precisa de painel e textos atribuídos.", this);
            return;
        }

        activeDialogue = dialogue;
        chapterConversation = ChapterProgression.Instance != null && dialogue.unlocksLightPulse;
        activeLines = chapterConversation ? ChapterProgression.Instance.LinesFor(dialogue) : dialogue.lines;
        activeSpeaker = speaker;
        lineIndex = 0;
        openedFrame = Time.frameCount;
        busyThroughFrame = Time.frameCount;
        panel.SetActive(true);

        ShowCurrentLine();
    }

    private void Advance()
    {
        lineIndex++;
        if (lineIndex < activeLines.Count)
        {
            ShowCurrentLine();
            return;
        }

        if (chapterConversation && ChapterProgression.Instance != null)
            ChapterProgression.Instance.DialogueFinished();
        else if (activeDialogue.unlocksLightPulse)
            QuestFlags.HasLightPulse = true;

        activeDialogue = null;
        activeLines = null;
        chapterConversation = false;
        activeSpeaker = null;
        panel.SetActive(false);
        busyThroughFrame = Time.frameCount;
    }

    private void ShowCurrentLine()
    {
        nameText.text = activeDialogue.speakerName;
        lineText.text = activeLines[lineIndex];
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
