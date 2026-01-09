using UnityEngine;
public class TogglePostProcessingCommand : IWeatherCommand
{
    public TogglePostProcessingCommand(WeatherManager manager, bool enable)
    {
        bool isEnabled = enable;
        if (manager.rainVolume != null && manager.clearVolume != null)
        {
            manager.rainVolume.enabled = isEnabled;
            manager.clearVolume.enabled = !isEnabled;
        }
        
    }
    
    
    // Execute the command to toggle post-processing volumes
    // Maybe in future update it to accept parameters for more control
    // And make a changes gradually over time (with Coroutines)
    
    public void Execute()
    {
        // FIXME: This method is currently empty because the toggling logic is handled in the constructor.
        Debug.Log($"Post-processing volumes toggled to {(WeatherManager.Instance.rainVolume.enabled ? "Rain" : "Clear")} mode.");
    }

}