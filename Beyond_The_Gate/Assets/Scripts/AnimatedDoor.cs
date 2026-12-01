using UnityEngine;
using UnityEngine.Events;

public class AnimatedDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string openTriggerName = "Open";
    [SerializeField] private string promptText = "Press E to open the door";

    [Header("Open-door event")]
    public UnityEvent onDoorOpened;

    private bool isUnlocked = false;
    private bool isOpened = false;

    private void Awake()
    {
        if (doorAnimator == null)
            doorAnimator = GetComponent<Animator>();
    }

    public void UnlockDoor()
    {
        isUnlocked = true;
        Debug.Log("Door unlocked!");
    }

    public string GetPromtText()
    {
        if (isOpened) return string.Empty;
        return isUnlocked ? "Press E to open the door" : "Locked, required power";
    }

    public void Interact(PlayerInventory player)
    {
        if (isOpened) return;

        if (!isUnlocked)
        {
            Debug.Log("The doors are locked. Power needs to be supplied from the electrical panel!");
            return;
        }

        isOpened = true;
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openTriggerName);
        }
        onDoorOpened?.Invoke();
    }
}
