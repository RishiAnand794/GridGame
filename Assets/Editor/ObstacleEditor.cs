// ObstacleEditor.cs
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ObstacleDataSO))]
public class ObstacleEditor : Editor
{
    private GUIStyle onStyle;
    private GUIStyle offStyle;

    public override void OnInspectorGUI()
    {
        ObstacleDataSO data = (ObstacleDataSO)target;

        // Ensure the tileStates array is initialized and has the correct length
        if (data.tileStates == null || data.tileStates.Length != 100)
        {
            data.tileStates = new bool[100];
        }

        EditorGUILayout.LabelField("Obstacle Grid (Toggle OFF = Obstacle)", EditorStyles.boldLabel);

        InitStyles();

        // Draw the grid of toggles
        // We will draw the grid in reverse order so that (0,0) is at the bottom left corner
        for (int y = 9; y >= 0; y--) 
        {
            EditorGUILayout.BeginHorizontal();

            // Draw a horizontal row of toggles
            for (int x = 0; x < 10; x++)
            {
                int index = y * 10 + x;

                // Get the current value of the tile state
                bool currentValue = data.tileStates[index];

                GUIStyle style = currentValue ? onStyle : offStyle;

                // Create a toggle for each tile
                bool newValue = GUILayout.Toggle(currentValue, "", style, GUILayout.Width(25), GUILayout.Height(25));
                if (newValue != currentValue)
                {
                    data.tileStates[index] = newValue;
                    EditorUtility.SetDirty(data);
                }
            }
            EditorGUILayout.EndHorizontal();
        }
    }


    private void InitStyles()
    {
        // Initialize styles for the toggle buttons when they are on
        if (onStyle == null)
        {
            onStyle = new GUIStyle(GUI.skin.toggle);
            onStyle.normal.textColor = Color.green;
            onStyle.onNormal.background = Texture2D.whiteTexture;
        }

        // Initialize styles for the toggle buttons when they are off
        if (offStyle == null)
        {
            offStyle = new GUIStyle(GUI.skin.toggle);
            offStyle.normal.textColor = Color.red;
            offStyle.normal.background = Texture2D.blackTexture;
        }
    }
}
