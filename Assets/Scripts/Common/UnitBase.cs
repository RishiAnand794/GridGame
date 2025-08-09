using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public abstract class UnitBase : MonoBehaviour
{
    protected int gridWidth = 10;
    protected int gridHeight = 10;
    protected bool isMoving = false;

    public int currentX;
    public int currentY;
    public float moveSpeed = 3f;
    public ObstacleDataSO obstacleData;

    /// Set the grid position of the unit
    public virtual void SetGridPosition(int x, int y)
    {
        currentX = x;
        currentY = y;
        transform.position = new Vector3(x, 0.5f, y);
    }

    /// Move the unit to a specific tile
    protected IEnumerator FollowPath(List<Path> path)
    {
        isMoving = true;

        // Ensure the path is not empty
        foreach (Path node in path)
        {
            Vector3 targetPos = new Vector3(node.x, 0.5f, node.y);

            // Move towards the target position
            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                yield return null;
            }

            currentX = node.x;
            currentY = node.y;
        }

        isMoving = false;
    }
}
