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

    [Header("Radio sounds")]
    [SerializeField] private AudioSource radioAudioSource;
    [SerializeField] private AudioClip radioSwitchSfx; // Replica swithicg sound 
    [SerializeField] private AudioClip typingSfx;      // Short sound of a letter being typed
    [Range(0f, 1f)]
    [SerializeField] private float typingVolume = 0.35f;
    [SerializeField] private int charsPerSound = 2;    // Sound plays every 2 characters typed

    [Header("Events following the completion of specific dialogues")]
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

            // Sound of switching / start of a new radio transmission
            if (radioAudioSource != null && radioSwitchSfx != null)
            {
                radioAudioSource.pitch = 1f;
                radioAudioSource.PlayOneShot(radioSwitchSfx);
            }

            // Skip 1 frame so that the previous click isn't registered twice
            yield return null;

            string prefix = $"<color=#5CE1E6><b>{currentLine.speakerName}:</b></color> ";
            string fullText = prefix + currentLine.subtitleText;

            if (subtitleText != null)
            {
                subtitleText.text = prefix;
                float timer = 0f;
                int charIndex = 0;

                while (charIndex < currentLine.subtitleText.Length)
                {
                    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        subtitleText.text = fullText;
                        yield return null;
                        break;
                    }

                    timer += Time.deltaTime;
                    if (timer >= typingSpeed)
                    {
                        timer = 0f;
                        char currentChar = currentLine.subtitleText[charIndex];
                        subtitleText.text += currentChar;

                        // Play the typing sound only for visible characters. 
                        if (typingSfx != null && radioAudioSource != null && !char.IsWhiteSpace(currentChar) && charIndex % charsPerSound == 0)
                        {
                            radioAudioSource.pitch = Random.Range(0.95f, 1.05f);
                            radioAudioSource.PlayOneShot(typingSfx, typingVolume);
                        }

                        charIndex++;
                    }

                    yield return null;
                }

                subtitleText.text = fullText + " <color=#AAAAAA><size=80%>[LMB]</size></color>";
            }

            // Waiting for a left-click to proceed to the next line of dialogue
            yield return new WaitUntil(() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

            if (currentItem.isLastLineInSequence && currentItem.ownerSequence != null)
            {
                TriggerCompletionHooks(currentItem.ownerSequence);
            }
        }

        // Final switching sound when clicking the left mouse button on the last line of dialogue
        if (radioAudioSource != null && radioSwitchSfx != null)
        {
            radioAudioSource.pitch = 1f;
            radioAudioSource.PlayOneShot(radioSwitchSfx);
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