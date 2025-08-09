using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class ObstacleManager : MonoBehaviour
{
    [SerializeField] private ObstacleDataSO obstacleData;
    [SerializeField] private Transform obstacleParent;
    [SerializeField] private GameObject obstaclePrefab;

    private void Start()
    {
        GenerateObstacles();
    }

    // This method is used to generate obstacles based on the obstacle data.
    [ContextMenu("Generate Obstacles")]
    public void GenerateObstacles()
    {
        if (obstacleParent == null || obstacleData == null)
        {
            return;
        }

        foreach (Transform child in obstacleParent)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                DestroyImmediate(child.gameObject);
            }
            else
            {
                Destroy(child.gameObject);
            }
#else
            Destroy(child.gameObject);
#endif
        }

        // Loop through the tile states in the obstacle data and instantiate obstacles where needed.
        for (int i = 0; i < obstacleData.tileStates.Length; i++)
        {
            if (!obstacleData.tileStates[i])
            {
                int x = i % 10;
                int y = i / 10;

                GameObject obstacle = Instantiate(obstaclePrefab);
                obstacle.transform.position = new Vector3(x, 0.5f, y);
                obstacle.transform.localScale = Vector3.one * 0.9f;
                obstacle.transform.SetParent(obstacleParent);
            }
        }
    }
}
