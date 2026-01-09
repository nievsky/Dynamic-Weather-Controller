using UnityEngine;
using System.Collections;
public interface IWeatherCommand
{
    void Execute();
}

public class LightningStrikeCommand : IWeatherCommand
{
    private Light _lightningLight;
    private float _flashIntensity;
    private float _originalIntensity;

    public LightningStrikeCommand(Light light, float intensity)
    {
        _lightningLight = light;
        _flashIntensity = intensity;
        _originalIntensity = light.intensity;
    }

    public void Execute()
    {
        // In a real project, you'd use a Coroutine for a flicker effect.
        // For a basic pattern implementation, we toggle it.
        if (_lightningLight != null)
        {
            // Start a simple sequence (using a static helper or the manager)
            WeatherManager.Instance.StartCoroutine(FlashSequence());
        }
    }

    private IEnumerator FlashSequence()
    {
        _lightningLight.intensity = _flashIntensity;
        yield return new WaitForSeconds(0.1f);
        _lightningLight.intensity = _originalIntensity * 2.0f; // flicker
        yield return new WaitForSeconds(0.05f);
        _lightningLight.intensity = _flashIntensity;
        yield return new WaitForSeconds(0.1f);
        _lightningLight.intensity = _originalIntensity;
    }
}