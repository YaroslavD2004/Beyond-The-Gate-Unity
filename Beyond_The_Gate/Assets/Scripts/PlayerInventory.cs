using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    private HashSet<string> collectedItems = new HashSet<string>();

    public void AddItem(string itemID)
    {
        collectedItems.Add(itemID);
        Debug.Log($"Selected: {itemID}");
    }

    public bool HasItem(string itemID)
    {
        return collectedItems.Contains(itemID);
    }
    
    public void RemoveItem(string itemID)
    {
        collectedItems.Remove(itemID);
    }
}




