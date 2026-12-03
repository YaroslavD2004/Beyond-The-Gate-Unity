using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [Header("Item pickup sound")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip pickupSound;

    private HashSet<string> collectedItems = new HashSet<string>();

    public void AddItem(string itemID)
    {
        collectedItems.Add(itemID);
        Debug.Log($"Selected: {itemID}");

        // Sound
        if (sfxSource != null && pickupSound != null)
        {
            sfxSource.pitch = Random.Range(0.95f, 1.05f);
            sfxSource.PlayOneShot(pickupSound);
        }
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




