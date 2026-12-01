using UnityEngine;

public class RadioZoneTrigger : MonoBehaviour
{
    [SerializeField] private DialogueSequence dialogueToPlay;
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && triggerOnce) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;
            if (RadioManager.Instance != null)
            {
                RadioManager.Instance.PlayDialogue(dialogueToPlay);
            }
        }
    }
}
