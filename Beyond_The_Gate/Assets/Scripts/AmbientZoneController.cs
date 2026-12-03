using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientZoneController : MonoBehaviour
{
    public static AmbientZoneController Instance { get; private set; }

    [Header("Parameters in an open area")]
    [SerializeField] private float outdoorVolume = 0.35f;
    [SerializeField] private float outdoorCutoff = 22000f;
    [SerializeField] private float transitionSpeed = 2.5f;

    private AudioSource ambientSource;
    private AudioLowPassFilter lowPassFilter;

    private float targetVolume;
    private float targetCutoff;

    private void Awake()
    {
        Instance = this;
        ambientSource = GetComponent<AudioSource>();
        lowPassFilter = GetComponent<AudioLowPassFilter>();

        targetVolume = outdoorVolume;
        targetCutoff = outdoorCutoff;
    }

    private void Update()
    {
        if (ambientSource != null)
            ambientSource.volume = Mathf.MoveTowards(ambientSource.volume, targetVolume, transitionSpeed * 0.25f * Time.deltaTime);

        if (lowPassFilter != null)
            lowPassFilter.cutoffFrequency = Mathf.MoveTowards(lowPassFilter.cutoffFrequency, targetCutoff, transitionSpeed * 6000f * Time.deltaTime);
    }

    public void SetZoneParameters(float volume, float cutoffFrequency)
    {
        targetVolume = volume;
        targetCutoff = cutoffFrequency;
    }

    public void ResetToOutdoor()
    {
        targetVolume = outdoorVolume;
        targetCutoff = outdoorCutoff;
    }
}
