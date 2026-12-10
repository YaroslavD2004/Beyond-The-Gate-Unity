using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class FinalDialogueEnding : MonoBehaviour
{
    [Header("Final dialogue data")]
    [SerializeField] private DialogueSequence finalDialogue; // Asset 05_Final
    [SerializeField] private float typingSpeed = 0.025f;

    [Header("Link to final UI (the same as in RadioManager)")]
    [SerializeField] private GameObject subtitlePanel;
    [SerializeField] private TextMeshProUGUI subtitleText;

    [Header("Radio switching sound")]
    [SerializeField] private AudioSource radioAudioSource;
    [SerializeField] private AudioClip radioSwitchSfx;

    [Header("Player blocking and dimming")]
    [SerializeField] private MonoBehaviour playerControllerScript; // Object Player
    [SerializeField] private Image fadeImage; // Black full-screen image (Alpha = 0)
    [SerializeField] private float fadeDuration = 2.5f;

    [Header("Next scene (optional)")]
    [SerializeField] private string nextSceneName = "";

    private bool isStarted = false;

    // Triggered by an event CarEvacuation -> On Evacuation Success ()
    public void StartFinalSequence()
    {
        if (isStarted) return;
        isStarted = true;

        // 1. Immediately block the player's movement and view.
        if (playerControllerScript != null)
        {
            playerControllerScript.enabled = false;
        }

        // 2. Trigger the final dialogue, followed by a fade to black.
        StartCoroutine(FinalDialogueAndFadeRoutine());
    }

    private IEnumerator FinalDialogueAndFadeRoutine()
    {
        if (finalDialogue != null && finalDialogue.lines.Length > 0)
        {
            if (subtitlePanel != null)
                subtitlePanel.SetActive(true);

            foreach (DialogueLine line in finalDialogue.lines)
            {
                if (radioAudioSource != null && radioSwitchSfx != null)
                {
                    radioAudioSource.PlayOneShot(radioSwitchSfx);
                }

                // Skip 1 frame so that the previous click doesn't cause a line of dialogue to be missed.
                yield return null;

                string prefix = $"<color=#5CE1E6><b>{line.speakerName}:</b></color> ";
                string fullText = prefix + line.subtitleText;

                if (subtitleText != null)
                {
                    subtitleText.text = prefix;
                    float timer = 0f;
                    int charIndex = 0;

                    while (charIndex < line.subtitleText.Length)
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
                            subtitleText.text += line.subtitleText[charIndex];
                            charIndex++;
                        }

                        yield return null;
                    }

                    subtitleText.text = fullText + " <color=#AAAAAA><size=80%>[LMB]</size></color>";
                }

                // Waiting for a left-click from the player.
                yield return new WaitUntil(() => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            }

            if (subtitlePanel != null)
                subtitlePanel.SetActive(false);
        }

        // 3. When the dialogue is completely finished, smoothly fade the screen to black.
        if (fadeImage != null)
        {
            Color color = fadeImage.color;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                color.a = Mathf.Clamp01(elapsed / fadeDuration);
                fadeImage.color = color;
                yield return null;
            }

            color.a = 1f;
            fadeImage.color = color;
        }

        // 4. Load the next scene if its name is specified.
        yield return new WaitForSeconds(0.5f);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}