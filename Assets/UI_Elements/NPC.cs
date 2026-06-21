using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Button continueButton;

    [Header("Dialogue")]
    [TextArea] public string[] dialogue;
    [SerializeField] private float wordSpeed = 0.03f;

    // Runtime
    private int index;
    private bool playerInRange;
    private bool isTyping;
    private bool dialoguesComplete;
    private Coroutine typingRoutine;

    void Awake()
    {
        if (dialoguePanel) dialoguePanel.SetActive(false);
        if (dialogueText) dialogueText.text = "";
        if (continueButton)
        {
            continueButton.gameObject.SetActive(false);
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(OnContinueClicked); // click to advance
        }

        index = 0;
        isTyping = false;
        dialoguesComplete = false;
    }

    // No key handling in Update — progression is via button click only

    // --- UI Button hook ---
    private void OnContinueClicked()
    {
        if (!dialoguePanel || !dialoguePanel.activeSelf) return;

        if (isTyping)
            FinishCurrentLineInstant();  // first click finishes the line instantly
        else
            NextLine();                  // next click advances to the next line
    }

    // --- Open / Close ---
    private void OpenDialogue()
    {
        if (dialoguesComplete) return;
        if (!dialoguePanel || !dialogueText || dialogue == null || dialogue.Length == 0) return;

        dialoguePanel.SetActive(true);
        continueButton?.gameObject.SetActive(false);

        index = Mathf.Clamp(index, 0, dialogue.Length - 1);
        StartTypingCurrentLine();
    }

    private void CloseDialogue()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = null;
        isTyping = false;

        if (continueButton) continueButton.gameObject.SetActive(false);
        if (dialoguePanel) dialoguePanel.SetActive(false);
        if (dialogueText) dialogueText.text = "";
        // NOTE: we do NOT reset index or dialoguesComplete here.
        // They reset only when the player exits the trigger.
    }

    // --- Typing ---
    private void StartTypingCurrentLine()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(SafeCurrentLine()));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        if (continueButton) continueButton.gameObject.SetActive(false);
        dialogueText.text = "";

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(wordSpeed);
        }

        isTyping = false;
        if (continueButton) continueButton.gameObject.SetActive(true);
        typingRoutine = null;
    }

    private void FinishCurrentLineInstant()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = null;
        isTyping = false;

        dialogueText.text = SafeCurrentLine();
        if (continueButton) continueButton.gameObject.SetActive(true);
    }

    private void NextLine()
    {
        if (index < dialogue.Length - 1)
        {
            index++;
            StartTypingCurrentLine();
        }
        else
        {
            // End of dialogue: close and require exit/re-enter to restart
            dialoguesComplete = true;
            CloseDialogue();
        }
    }

    private string SafeCurrentLine()
    {
        if (dialogue == null || dialogue.Length == 0) return "";
        index = Mathf.Clamp(index, 0, dialogue.Length - 1);
        return dialogue[index];
    }

    // --- Triggers ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;

        // Auto-open immediately on arrival (only if not already completed)
        if (!dialoguePanel.activeSelf && !dialoguesComplete)
            OpenDialogue();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;

        // Reset so the dialogue can start over next time the player returns
        CloseDialogue();
        index = 0;
        dialoguesComplete = false;
    }
}
