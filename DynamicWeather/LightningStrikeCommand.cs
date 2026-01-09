using UnityEngine;
using System.Collections;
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
        if (_lightningLight != null)
        {
            // Start a simple sequence (using a static helper or the manager)
            // We use class that inherit from MonoBehaviour to run Coroutine (to avoid complexity here)
            // We can also add here sound effects or particle effects for lightning to be executed at once
            //
            WeatherManager.Instance.StartCoroutine(FlashSequence());
        }
    }

    private IEnumerator FlashSequence()
    {
        _lightningLight.intensity = _flashIntensity;
        yield return new WaitForSeconds(0.1f);
        _lightningLight.intensity = _originalIntensity * 2.0f; 
        yield return new WaitForSeconds(0.05f);
        _lightningLight.intensity = _flashIntensity;
        yield return new WaitForSeconds(0.1f);
        _lightningLight.intensity = _originalIntensity;
    }
}