using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MouseTileDetect : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private TextMeshProUGUI positionText;

    void Update()
    {
        // Check if the mouse is over a tile and update the position text
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Tile tileInfo = hit.collider.GetComponent<Tile>();
            if (tileInfo != null)
            {
                positionText.text = $"Tile: ({tileInfo.x}, {tileInfo.y})";
            }
        }
    }
}
