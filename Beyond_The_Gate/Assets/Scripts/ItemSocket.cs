using UnityEngine;
using UnityEngine.Events;

public class ItemSocket : MonoBehaviour, IInteractable
{
    [Header("Settings of Obj")]
    [SerializeField] private string requiredItemID = "Fuse_01"; 
    [SerializeField] private GameObject visualObjectInSocket; // Disabled fuse module inside the panel

    [Header("Event after inserting")]
    public UnityEvent onItemPlaced; // turning ON the lights, opening the doors, sound, etc.

    private bool isPlaced = false;

    private void Start()
    {
        if (visualObjectInSocket != null)
            visualObjectInSocket.SetActive(false);
    }
            
    public string GetPromtText()
    {
        if (isPlaced) return string.Empty;
        return $"Press E to insert {requiredItemID}";
    }

    public void Interact(PlayerInventory player)
    {
        if (isPlaced) return;

        if (player.HasItem(requiredItemID))
        {
            player.RemoveItem(requiredItemID);
            isPlaced = true;

            if (visualObjectInSocket != null)
                visualObjectInSocket.SetActive(true); // A fuse appears in the panel

            onItemPlaced.Invoke(); // Triggering subsequent logic
        }
        else
        {
            Debug.Log($"You need {requiredItemID} to place here.");
        }
    }
}


