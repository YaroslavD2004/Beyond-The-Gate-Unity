using UnityEngine;

public class PickupItems : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemID = "Fuse_01";
    [SerializeField] private string promtText = "press E to pick up this item";

    public string GetPromtText() => promtText;

    public void Interact(PlayerInventory player)
    {
        if (player == null)
        {
            Debug.LogError("The component is missing from the player object PlayerInventory!");
            return;
        }

        player.AddItem(itemID);
        gameObject.SetActive(false);
    }
}