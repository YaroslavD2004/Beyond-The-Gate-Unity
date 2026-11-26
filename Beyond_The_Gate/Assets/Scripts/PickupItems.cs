using UnityEngine;

public class PickupItems : MonoBehaviour
{
    [SerializeField] private string itemID = "Fuse_01";
    [SerializeField] private string promtText = "press E to pick up this item";

    public string getPromttext() => promtText;

    public void Interact(PlayerInventory player)
    {
        player.AddItem(itemID);
        gameObject.SetActive(false); // Hide the picked-up item from the scene
    }
}
  
