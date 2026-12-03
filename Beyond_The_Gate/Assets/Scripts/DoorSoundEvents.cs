using UnityEngine;

public class DoorSoundEvents : MonoBehaviour
{
    [SerializeField] private AudioSource doorSource;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    public void PlayOpenSound()
    {
        if (doorSource != null && openClip != null)
            doorSource.PlayOneShot(openClip);
    }

    public void PlayCloseSound()
    {
        if (doorSource != null && closeClip != null)
            doorSource.PlayOneShot(closeClip);
    }
}
