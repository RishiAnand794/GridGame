using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int y;

    /// Set the position of the tile in the grid
    public void SetPosition(int xPos, int yPos)
    {
        x = xPos;
        y = yPos;
    }
}
