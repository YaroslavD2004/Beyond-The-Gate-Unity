using UnityEngine;
using UnityEngine.Events;

public class CarEvacuation : MonoBehaviour, IInteractable
{
    [Header("Evacuation conditions")]
    [SerializeField] private string requiredSampleID = "VirusSample";

    private bool isCarRepaired = false;
    private bool hasEvacuated = false;

    [Header("Final event")]
    public UnityEvent onEvacuationSuccess;

    // Invoke cars ItemSocket, when all items added
    public void SetCarRepaired()
    {
        isCarRepaired = true;
        Debug.Log("Car is ready! Needed virus sample.");
    }

    public string GetPromtText()
    {
        if (hasEvacuated) return string.Empty;
        if (!isCarRepaired) return "Car needs fuel and battery";
        return "Press E to evacuate";
    }

    public void Interact(PlayerInventory player)
    {
        if (hasEvacuated) return;

        // 1. Check if the car is ready to go
        if (!isCarRepaired)
        {
            Debug.Log("Car is not ready! Add fuel and insert the battery.");
           return;
        }

        // 2. Check if the player has the required virus sample
        if (!player.HasItem(requiredSampleID))
        {
            Debug.Log("You need the virus sample to evacuate!");
            return;
        }

        // 3. Two conditions are met, proceed with evacuation
        hasEvacuated = true;
        Debug.Log("Evacuation successful!");
        onEvacuationSuccess.Invoke();
    }
}
