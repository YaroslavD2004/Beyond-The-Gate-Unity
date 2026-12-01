using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.InputSystem;

public class SafeKeypad : MonoBehaviour, IInteractable
{
    [Header("Setting the safe code")]
    [SerializeField] private string correctCode = "4815"; // Code that the player will find in the tent
    [SerializeField] private int maxDigits = 4;

    [Header("Link to UI")]
    [SerializeField] private GameObject keypadPanel;
    [SerializeField] private TextMeshProUGUI displayText;

    [Header("Player Control")]
    [SerializeField] private MonoBehaviour playerControllerScript; // FirstPersonController

    [Header("Event with the correct code")]
    public UnityEvent onCodeAccepted;

    private string currentInput = "";
    private bool isUnlocked = false;
    private bool isUIOpen = false;

    private void Update()
    {
        // Allow closing the panel using the Escape key, if it is open.
        if (isUIOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseKeypad();
        }
    }

    public string GetPromtText()
    {
        return isUnlocked ? string.Empty : "Press E to enter code";
    }

    public void Interact(PlayerInventory player)
    {
        if (isUnlocked || isUIOpen) return;
        OpenKeypad();
    }

    public void OpenKeypad()
    {
        isUIOpen = true;
        currentInput = "";
        UpdateDisplay();

        if (keypadPanel != null)
            keypadPanel.SetActive(true);

        if (playerControllerScript != null)
            playerControllerScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseKeypad()
    {
        isUIOpen = false;

        if (keypadPanel != null)
            keypadPanel.SetActive(false);

        if (playerControllerScript != null)
            playerControllerScript.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Buttons 0-9
    public void PressDigit(string digit)
    {
        if (isUnlocked || currentInput.Length >= maxDigits) return;

        currentInput += digit;
        UpdateDisplay();
    }

    // Button C (Clear)
    public void ClearInput()
    {
        if (isUnlocked) return;

        currentInput = "";
        UpdateDisplay();
    }

    // Button OK (Enter)
    public void CheckCode()
    {
        if (isUnlocked) return;

        if (currentInput == correctCode)
        {
            isUnlocked = true;
            if (displayText != null) displayText.text = "OPEN";

            CloseKeypad();
            onCodeAccepted?.Invoke();
        }
        else
        {
            currentInput = "";
            if (displayText != null) displayText.text = "ERROR";
        }
    }

    private void UpdateDisplay()
    {
        if (displayText == null) return;
        displayText.text = currentInput.PadRight(maxDigits, '-');
    }
}
