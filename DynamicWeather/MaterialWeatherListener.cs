using UnityEngine;
using System.Collections.Generic;

public class MaterialWeatherListener : MonoBehaviour
{
    [Header("Target Materials")]
    [Tooltip("Add materials here that should react to rain.")]
    public List<Material> affectedMaterials = new List<Material>();

    [Header("Roughness Settings")]
    [Range(0, 1)] public float dryRoughness = 0.8f;
    [Range(0, 1)] public float wetRoughness = 0.2f; // Lower is shinier/wetter

    private void OnEnable()
    {
        // Subscribe to the Mediator (WeatherManager)
        WeatherManager.OnWeatherChanged += HandleWeatherChange;
    }

    private void OnDisable()
    {
        // Always unsubscribe to avoid memory leaks
        WeatherManager.OnWeatherChanged -= HandleWeatherChange;
    }

    private void HandleWeatherChange(IWeatherState newState)
    {
        // Determine the target roughness based on the state type
        float targetRoughness = (newState is RainWeatherState) ? wetRoughness : dryRoughness;

        // Apply to all materials in our list
        foreach (Material mat in affectedMaterials)
        {
            if (mat != null)
            {
                mat.SetFloat("_Smoothness", 1.0f - targetRoughness); 
            }
        }
        
        Debug.Log($"Object {gameObject.name} updated materials for {newState.StateName}");
    }
}