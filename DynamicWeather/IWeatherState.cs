using UnityEngine;

// The Abstract State
public interface IWeatherState
{
    string StateName { get; }
    void EnterState(WeatherManager manager);
    void UpdateState(WeatherManager manager);
    void ExitState(WeatherManager manager);
}

// Concrete State: Clear Weather
public class ClearWeatherState : IWeatherState
{
    public string StateName => "Clear";

    public void EnterState(WeatherManager manager)
    {
        RenderSettings.fog = false;
        IWeatherCommand postProcessing = new TogglePostProcessingCommand(manager, false);
        postProcessing.Execute();
        Debug.Log("Transitioned to Clear Weather");
        
    }

    public void UpdateState(WeatherManager manager) { }

    public void ExitState(WeatherManager manager) { }
}

// Concrete State: Rain Weather
public class RainWeatherState : IWeatherState
{
    public string StateName => "Rainy";

    public void EnterState(WeatherManager manager)
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.8f, 0.8f, 0.8f);
        manager.ToggleParticleSystem("Rain", true);
        IWeatherCommand postProcessing = new TogglePostProcessingCommand(manager, true);
        postProcessing.Execute();
    }

    public void UpdateState(WeatherManager manager)
    {
        // Dynamic logic: Rain gets heavier over time
    }

    public void ExitState(WeatherManager manager)
    {
        manager.ToggleParticleSystem("Rain", false);
    }
}