using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class  RadioManager : MonoBehaviour
{
    public static RadioManager Instance { get; private set; }

    [Header("UI Settings")]
    [SerializeField] private GameObject subtitlePanel;
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private float typingSpeed = 0.025f;

    [Header("Radio switching sound")]
    [SerializeField] private AudioSource radioAudioSource;
    [SerializeField] private AudioClip radioSwitchSfx;

    private bool hasRadio = false;
    private Queue<DialogueLine> lineQueue = new Queue<DialogueLine>();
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

        foreach (DialogueLine line in sequence.lines)
        {
            lineQueue.Enqueue(line);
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
            DialogueLine currentLine = lineQueue.Dequeue();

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
        }

        if (subtitlePanel != null)
            subtitlePanel.SetActive(false);

        isPlaying = false;
    }
}
