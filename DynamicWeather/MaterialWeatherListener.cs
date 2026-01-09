using UnityEngine;
using System.Collections.Generic;

public class MaterialWeatherListener : MonoBehaviour
{
    private WeatherManager weatherManager;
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
        float wetRoughness = WeatherManager.Instance.wetRoughness;  
        float dryRoughness = WeatherManager.Instance.dryRoughness;
        List<Material> affectedMaterials = WeatherManager.Instance.affectedMaterials;
        
        // Update roughness during runtime by checking the state type and event
        float targetRoughness = (newState is RainWeatherState) ? wetRoughness : dryRoughness;

        // Apply to all materials in our list
        foreach (Material mat in affectedMaterials)
        {
            if (mat != null)
            {
                mat.SetFloat("_Smoothness", targetRoughness); 
            }
        }
        
        Debug.Log($"Object {gameObject.name} updated materials for {newState.StateName}");
    }
}