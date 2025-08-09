using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public class PlayerController : UnitBase
{
    [SerializeField]private Camera cam;

    public static event Action OnPlayerMoved;

    void Start()
    {
        SetGridPosition(0, 0);
    }

    void Update()
    {
        // Check if the player is currently moving
        if (isMoving)
        {
            return;
        }

        // Check for mouse input to select a tile
        if (Input.GetMouseButtonDown(0))
        {
            // Cast a ray from the camera to the mouse position
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Tile tile = hit.collider.GetComponent<Tile>();
                if (tile != null)
                {
                    MoveToTile(tile.x, tile.y);
                }
            }
        }
    }


    // Sets the player's position on the grid
    void MoveToTile(int targetX, int targetY)
    {
        GridPathfinder pathfinder = new GridPathfinder(obstacleData.tileStates, gridWidth, gridHeight);
        List<Path> path = pathfinder.FindPath(currentX, currentY, targetX, targetY);

        if (path != null && path.Count > 0)
        {
            StartCoroutine(MoveAndNotify(path));
        }
    }

    private IEnumerator MoveAndNotify(List<Path> path)
    {
        // Ensure the player is not already moving
        yield return StartCoroutine(FollowPath(path));
        OnPlayerMoved?.Invoke();
    }
}
