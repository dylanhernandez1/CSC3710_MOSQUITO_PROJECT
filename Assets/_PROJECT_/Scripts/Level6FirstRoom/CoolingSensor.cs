using UnityEngine;
using TMPro;

public class CoolingSensor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text temperatureStatus;
    [SerializeField] private Light[] sensorLights;
    [SerializeField] private Renderer[] sensorFields;
    [SerializeField] private Material emergencyMaterial;
    [SerializeField] private EmergencyDoor emergencyDoor;

    [Header("Settings")]
    [SerializeField] private Color emergencyColor = Color.red;

    private bool triggered = false;

    private void OnTriggerStay(Collider other)
    {
        if (triggered)
            return;

        PlayerManager player =
            other.GetComponentInParent<PlayerManager>();

        if (player == null)
            return;

        if (player.CurrentCondition == "heated")
        {
            ActivateEmergency();
        }
    }

    private void ActivateEmergency()
    {
        triggered = true;

        // Update temperature display
        if (temperatureStatus != null)
        {
            temperatureStatus.text = "CRITICAL TEMPERATURE";
            temperatureStatus.color = emergencyColor;
        }

        // Change sensor lights
        foreach (Light sensorLight in sensorLights)
        {
            if (sensorLight != null)
                sensorLight.color = emergencyColor;
        }

        // Change sensor field materials
        foreach (Renderer field in sensorFields)
        {
            if (field != null && emergencyMaterial != null)
                field.material = emergencyMaterial;
        }

        Debug.Log("Thermal emergency triggered!");

        if (emergencyDoor != null)
        {
            emergencyDoor.Open();
        }
    }
}