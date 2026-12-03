using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Камери та об'єкти")]
    [SerializeField] private Camera menuCamera;
    [SerializeField] private GameObject playerRoot;      // Character's root object 
    [SerializeField] private GameObject mainMenuPanel;   // MainMenu object in the Canvas
    [SerializeField] private GameObject[] gameplayUI;    

    [Header("Затемнення")]
    [SerializeField] private Image fadeScreen;           
    [SerializeField] private float fadeDuration = 1.5f;

    private void Start()
    {
        // Display the menu and disable the player and the game interface.
        menuCamera.gameObject.SetActive(true);
        playerRoot.SetActive(false);
        mainMenuPanel.SetActive(true);

        foreach (GameObject ui in gameplayUI)
        {
            if (ui != null) ui.SetActive(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnPlayClicked()
    {
        StartCoroutine(StartGameRoutine());
    }

    private IEnumerator StartGameRoutine()
    {
        yield return StartCoroutine(Fade(0f, 1f)); // Screen gradually darkens.

        mainMenuPanel.SetActive(false);
        menuCamera.gameObject.SetActive(false);
        playerRoot.SetActive(true);

        foreach (GameObject ui in gameplayUI)
        {
            if (ui != null) ui.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yield return StartCoroutine(Fade(1f, 0f)); // The screen fades in, starting from the player's point of view.
    }

    // Finall
    public void ReturnToMenu()
    {
        StartCoroutine(ReturnToMenuRoutine());
    }

    private IEnumerator ReturnToMenuRoutine()
    {
        yield return StartCoroutine(Fade(0f, 1f));
        // returns all objects to their position after resetting the scene and reopens the menu
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnQuitClicked()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeScreen == null) yield break;
        fadeScreen.gameObject.SetActive(true);
        Color c = fadeScreen.color;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, elapsed / fadeDuration);
            fadeScreen.color = c;
            yield return null;
        }
        c.a = to;
        fadeScreen.color = c;
    }
}
