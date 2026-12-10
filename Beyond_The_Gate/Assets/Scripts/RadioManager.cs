using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class RadioManager : MonoBehaviour
{
    [System.Serializable]
    public class DialogueEndHook
    {
        public DialogueSequence targetDialogue;
        public UnityEvent onDialogueCompleted;
    }

    private struct QueuedLine
    {
        public DialogueLine line;
        public DialogueSequence ownerSequence;
        public bool isLastLineInSequence;
    }

    public static RadioManager Instance { get; private set; }

    [Header("UI Settings")]
    [SerializeField] private GameObject subtitlePanel;
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private float typingSpeed = 0.025f;

    [Header("Radio switching sound")]
    [SerializeField] private AudioSource radioAudioSource;
    [SerializeField] private AudioClip radioSwitchSfx;

    [Header("Events following the conclusion of specific dialogues")]
    [SerializeField] private List<DialogueEndHook> dialogueEndHooks = new List<DialogueEndHook>();

    private bool hasRadio = false;
    private Queue<QueuedLine> lineQueue = new Queue<QueuedLine>();
    private bool isPlaying = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void EquipRadio(DialogueSequence introDialogue = null)
    {
        hasRadio = true;
        if (introDialogue != null)
        {
            PlayDialogue(introDialogue);
        }
    }

    public void PlayDialogue(DialogueSequence sequence)
    {
        if (!hasRadio || sequence == null || sequence.lines.Length == 0) return;

        for (int i = 0; i < sequence.lines.Length; i++)
        {
            lineQueue.Enqueue(new QueuedLine
            {
                line = sequence.lines[i],
                ownerSequence = sequence,
                isLastLineInSequence = (i == sequence.lines.Length - 1)
            });
        }

        if (!isPlaying)
        {
            StartCoroutine(ProcessDialogueQueue());
        }
    }

    private IEnumerator ProcessDialogueQueue()
    {
        isPlaying = true;

        if (subtitlePanel != null)
            subtitlePanel.SetActive(true);

        while (lineQueue.Count > 0)
        {
            QueuedLine currentItem = lineQueue.Dequeue();
            DialogueLine currentLine = currentItem.line;

            // Play a hissing sound when switching to a new line of dialogue
            if (radioAudioSource != null && radioSwitchSfx != null)
            {
                radioAudioSource.PlayOneShot(radioSwitchSfx);
            }

            // Skip 1 frame so that the previous right-click isn't registered twice
            yield return null;

            string prefix = $"<color=#5CE1E6><b>{currentLine.speakerName}:</b></color> ";
            string fullText = prefix + currentLine.subtitleText;

            if (subtitleText != null)
            {
                subtitleText.text = prefix;
                float timer = 0f;
                int charIndex = 0;

                // Typewriter effect with the option to instantly skip text animation via left-click
                while (charIndex < currentLine.subtitleText.Length)
                {
                    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        subtitleText.text = fullText;
                        yield return null; // We wait for the next frame before expecting a click to proceed
                        break;
                    }

                    timer += Time.deltaTime;
                    if (timer >= typingSpeed)
                    {
                        timer = 0f;
                        subtitleText.text += currentLine.subtitleText[charIndex];
                        charIndex++;
                    }

                    yield return null;
                }

                // Add an indicator showing that you can right-click to continue
                subtitleText.text = fullText + " <color=#AAAAAA><size=80%>[LMB]</size></color>";
            }

            // The dialogue line remains on the screen until the player presses the LMB
            yield return new WaitUntil(() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

            // If this was the last line of this dialogue, trigger the bound event. (Objective)
            if (currentItem.isLastLineInSequence && currentItem.ownerSequence != null)
            {
                TriggerCompletionHooks(currentItem.ownerSequence);
            }
        }

        if (subtitlePanel != null)
            subtitlePanel.SetActive(false);

        isPlaying = false;
    }

    private void TriggerCompletionHooks(DialogueSequence completedSequence)
    {
        foreach (DialogueEndHook hook in dialogueEndHooks)
        {
            if (hook.targetDialogue == completedSequence)
            {
                hook.onDialogueCompleted?.Invoke();
            }
        }
    }
}