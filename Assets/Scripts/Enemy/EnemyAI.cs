using UnityEngine;
using System.Collections.Generic;

public class EnemyAI : UnitBase, IAI
{
    [SerializeField] public PlayerController player;

    void OnEnable()
    {
        PlayerController.OnPlayerMoved += TakeTurn;
    }

    void OnDisable()
    {
        PlayerController.OnPlayerMoved -= TakeTurn;
    }

    
    public void TakeTurn()
    {
        if (isMoving) return;

        // Find a tile adjacent to player
        Vector2Int[] directions =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

        // Ensure player is set
        Vector2Int targetTile = new Vector2Int(player.currentX, player.currentY);

        List<Path> bestPath = null;
        int shortestPathLength = int.MaxValue;

        // Get current position of the enemy
        foreach (var dir in directions)
        {
            int tx = player.currentX + dir.x;
            int ty = player.currentY + dir.y;

            if (tx < 0 || ty < 0 || tx >= gridWidth || ty >= gridHeight)
                continue;

            int index = ty * gridWidth + tx;
            if (!obstacleData.tileStates[index])
                continue;

            // If the tile is out of bounds or blocked, skip
            GridPathfinder pathfinder = new GridPathfinder(obstacleData.tileStates, gridWidth, gridHeight);
            List<Path> path = pathfinder.FindPath(currentX, currentY, tx, ty);

            // If path is null or empty, skip
            if (path != null && path.Count < shortestPathLength)
            {
                bestPath = path;
                shortestPathLength = path.Count;
            }
        }

        //Check if we found a valid path
        if (bestPath != null && bestPath.Count > 0)
        {
            StartCoroutine(FollowPath(bestPath));
        }
    }
}
