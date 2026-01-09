using UnityEngine;
using UnityEditor; // Required for Inspector customization

// This attribute tells Unity which component this script modifies
[CustomEditor(typeof(WeatherManager))]
public class WeatherManagerEditor : Editor
{
    // This function overrides how the component is drawn in the Inspector
    public override void OnInspectorGUI()
    {
        // 1. Draw the default Inspector (so you can still see particle references, etc.)
        DrawDefaultInspector();

        // Get a reference to the actual WeatherManager script on the object
        WeatherManager manager = (WeatherManager)target;

        // Add some spacing and a header
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Weather Controls (State Pattern)", EditorStyles.boldLabel);

        // 2. Create Buttons for States
        GUILayout.BeginHorizontal();

            if (GUILayout.Button("Set Clear"))
            {
                // Call the transition method directly on the target script
                manager.TransitionTo(new ClearWeatherState());
            }

            if (GUILayout.Button("Set Rain"))
            {
                 // Call the transition method directly on the target script
                manager.TransitionTo(new RainWeatherState());
            }

        GUILayout.EndHorizontal();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Events (Command Pattern)", EditorStyles.boldLabel);

        // 3. Create Button for a Command
        if (GUILayout.Button("Trigger Lightning Strike"))
        {
            // Find a light in the scene to affect (just for testing)
            Light mainLight = FindObjectOfType<Light>();
            if (mainLight != null)
            {
                // Create and execute the command instantly
                IWeatherCommand lightning = new LightningStrikeCommand(mainLight, 5.0f);
                lightning.Execute();
            }
            else
            {
                Debug.LogWarning("No Directional Light found for lightning command!");
            }
        }
        
        // Helpful info box
        EditorGUILayout.Space(5);
        EditorGUILayout.HelpBox("Use these buttons while the game is playing in the editor to test state transitions.", MessageType.Info);
    }
}