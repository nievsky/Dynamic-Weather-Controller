using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance { get; private set; }

    [Header("References")]
    public ParticleSystem rainParticles;
    public Light lightningLight; // The light used for lightning strikes
    
    public Volume rainVolume; 
    public Volume clearVolume;
    
    [Header("Target Materials")]
    [Tooltip("Add materials here that should react to rain.")]
    public List<Material> affectedMaterials = new List<Material>();

    [Header("Roughness Settings")]
    [Range(0, 1)] public float dryRoughness = 0.2f;
    [Range(0, 1)] public float wetRoughness = 0.8f; // Lower is shinier/wetter

    public static event Action<IWeatherState> OnWeatherChanged;
    private IWeatherState _currentState;

    private void Awake()
    {
        Instance = this;
    }

    public void TransitionTo(IWeatherState newState)
    {
        _currentState?.ExitState(this); // Exit current state if it exists
        _currentState = newState;
        _currentState.EnterState(this);
        OnWeatherChanged?.Invoke(_currentState);
    }

    // This method is called by our Editor buttons
    public void ExecuteLightning()
    {
        if (lightningLight != null)
        {
            // might be an error due to new structure
            IWeatherCommand strike = new LightningStrikeCommand(lightningLight, 8.0f);
            strike.Execute();
        }
        else 
        {
            Debug.LogWarning("Lightning Light reference is missing in WeatherManager.");
        }
    }
    
    
    public void ToggleParticleSystem(string effectName, bool isActive)
    {
        if (effectName == "Rain" && rainParticles != null)
        {
            if (isActive) rainParticles.Play(); else rainParticles.Stop();
        }
    }
}