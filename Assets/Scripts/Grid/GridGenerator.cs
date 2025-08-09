using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] private GameObject tilePrefab;

    void Start()
    {
        for (int x = 0; x < 10; x++)
        {
            for (int y = 0; y < 10; y++)
            {

                GameObject tileGO = Instantiate(tilePrefab, new Vector3(x, 0, y), Quaternion.identity);
                tileGO.name = $"Tile_{x}_{y}";

                Tile tile = tileGO.AddComponent<Tile>();
                tile.transform.SetParent(transform);
                tile.SetPosition(x, y);
            }
        }
    }
}
