using UnityEngine;
using System.Collections.Generic;

public class AmbientAudioZone : MonoBehaviour
{
    private static readonly List<AmbientAudioZone> activeZones = new List<AmbientAudioZone>();

    [Header("Zone settings")]
    [Range(0f, 1f)]
    [SerializeField] private float zoneVolume = 0.12f;
    [SerializeField] private float zoneCutoffFrequency = 750f;

    private void OnDisable()
    {
        activeZones.Remove(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || AmbientZoneController.Instance == null) return;

        activeZones.Remove(this);
        activeZones.Add(this);
        ApplyTopZone();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player") || AmbientZoneController.Instance == null) return;

        activeZones.Remove(this);
        ApplyTopZone();
    }

    private static void ApplyTopZone()
    {
        if (activeZones.Count > 0)
        {
            AmbientAudioZone current = activeZones[activeZones.Count - 1];
            AmbientZoneController.Instance.SetZoneParameters(current.zoneVolume, current.zoneCutoffFrequency);
        }
        else
        {
            AmbientZoneController.Instance.ResetToOutdoor();
        }
    }
}