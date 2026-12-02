using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
public class Interactable : MonoBehaviour
{
    [Header("Interação")]
    public TextMeshProUGUI promptText;
    public DialogueData dialogue;

    private InputAction interactAction;
    private bool playerInRange;

    private void Awake()
    {
        SphereCollider trigger = GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        interactAction = InputSystem.actions.FindAction("Interact");

        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    private void Update()
    {
        bool canInteract = playerInRange &&
                           !DialogueUI.Busy &&
                           DialogueUI.Instance != null &&
                           dialogue != null;

        if (promptText != null && promptText.gameObject.activeSelf != canInteract)
            promptText.gameObject.SetActive(canInteract);

        if (canInteract && interactAction != null && interactAction.WasPressedThisFrame())
        {
            if (promptText != null)
                promptText.gameObject.SetActive(false);
            DialogueUI.Instance.Open(dialogue);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }

    private void OnDisable()
    {
        playerInRange = false;
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }
}
