using UnityEngine;
using System;
using System.Collections.Generic;

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance { get; private set; }

    [Header("References")]
    public ParticleSystem rainParticles;
    public Light lightningLight; // The light used for lightning strikes

    public static event System.Action<IWeatherState> OnWeatherChanged;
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
            IWeatherCommand strike = new LightningStrikeCommand(lightningLight, 8.0f);
            strike.Execute();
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