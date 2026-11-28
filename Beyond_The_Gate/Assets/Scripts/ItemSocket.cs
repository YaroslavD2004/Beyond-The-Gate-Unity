using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class ItemSocket : MonoBehaviour, IInteractable
{
    [System.Serializable]
    public class SocketSlot
    {
        public string requiredItemID;
        public GameObject visualObjectInSocket;
        [HideInInspector] public bool isPlaced;
    }

    [Header("List of fuses for this panel")]
    [SerializeField] private List<SocketSlot> slots = new List<SocketSlot>();

    [Header("Event when ALL items are inserted")]
    public UnityEvent onAllItemsPlaced;

    private void Start()
    {
        foreach (var slot in slots)
        {
            if (slot.visualObjectInSocket != null)
                slot.visualObjectInSocket.SetActive(false);
        }
    }

    public string GetPromtText()
    {
        if (AreAllPlaced()) return string.Empty;
        return "Press E to insert fuses";
    }

    public void Interact(PlayerInventory player)
    {
        if (AreAllPlaced()) return;

        bool placedAny = false;

        foreach (var slot in slots)
        {
            if (!slot.isPlaced && player.HasItem(slot.requiredItemID))
            {
                player.RemoveItem(slot.requiredItemID);
                slot.isPlaced = true;

                if (slot.visualObjectInSocket != null)
                    slot.visualObjectInSocket.SetActive(true);

                placedAny = true;
                Debug.Log($"Inserted: {slot.requiredItemID}");
            }
        }

        if (!placedAny)
        {
            Debug.Log("Required fuses are not in the inventory!");
        }
        else if (AreAllPlaced())
        {
            Debug.Log("All fuses are inserted!");
            onAllItemsPlaced?.Invoke();
        }
    }

    private bool AreAllPlaced()
    {
        foreach (var slot in slots)
        {
            if (!slot.isPlaced) return false;
        }
        return true;
    }
}


