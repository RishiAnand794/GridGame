using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Grid/Obstacle Data")]
public class ObstacleDataSO : ScriptableObject
{
    public bool[] tileStates = new bool[100];
}
