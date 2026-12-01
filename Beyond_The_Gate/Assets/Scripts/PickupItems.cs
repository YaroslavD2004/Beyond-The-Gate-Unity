using UnityEngine;
using UnityEngine.Events;

public class PickupItems : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemID = "Fuse_01";
    [SerializeField] private string promtText = "press E to pick up this item";

    [Header("Event when picking up an item")]
    public UnityEvent onItemPickedUp;

    public string GetPromtText() => promtText;

    public void Interact(PlayerInventory player)
    {
        if (player == null)
        {
            Debug.LogError("The component is missing from the player object PlayerInventory!");
            return;
        }

        player.AddItem(itemID);
        onItemPickedUp?.Invoke();
        gameObject.SetActive(false);
    }
}