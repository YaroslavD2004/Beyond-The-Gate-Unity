using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FootstepAudio : MonoBehaviour
{
    [Header("Audio settings")]
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip[] footstepClips; 

    [Header("Step interval")]
    [SerializeField] private float walkStepInterval = 0.52f;
    [SerializeField] private float sprintStepInterval = 0.34f;
    [SerializeField] private float sprintSpeedThreshold = 5.5f; 

    private CharacterController controller;
    private float stepTimer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (footstepSource == null)
        {
            footstepSource = gameObject.AddComponent<AudioSource>();
            footstepSource.spatialBlend = 0f; // 2D sound for first-person perspective
        }
    }

    private void Update()
    {
        
        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
        float speed = horizontalVelocity.magnitude;

        if (!controller.isGrounded || speed < 0.2f || footstepClips.Length == 0)
        {
            stepTimer = 0f;
            return;
        }

        float currentInterval = speed >= sprintSpeedThreshold ? sprintStepInterval : walkStepInterval;
        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            PlayRandomFootstep();
            stepTimer = currentInterval;
        }
    }

    private void PlayRandomFootstep()
    {
        int index = Random.Range(0, footstepClips.Length);
        footstepSource.pitch = Random.Range(0.92f, 1.08f); // Slight tonal variation for realism
        footstepSource.PlayOneShot(footstepClips[index]);
    }
}