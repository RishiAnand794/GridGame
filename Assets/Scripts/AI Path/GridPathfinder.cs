using System.Collections.Generic;
using UnityEngine;

public class GridPathfinder
{
    private Path[,] grid;

    // Represents a single path node in the grid
    public GridPathfinder(bool[] walkableData, int width, int height)
    {
        grid = new Path[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int index = y * width + x;
                grid[x, y] = new Path(x, y, walkableData[index]);
            }
        }
    }

    // Finds a path from start to end using A* algorithm
    public List<Path> FindPath(int startX, int startY, int endX, int endY)
    {
        Path startNode = grid[startX, startY];
        Path endNode = grid[endX, endY];

        // Check if start and end nodes are walkable
        if (!endNode.isWalkable)
        {
            return null;
        }

        // Initialize open and closed lists
        List<Path> openList = new List<Path> { startNode };
        HashSet<Path> closedList = new HashSet<Path>();

        // Initialize costs for each node
        foreach (var node in grid)
        {
            node.gCost = int.MaxValue;
            node.parent = null;
        }

        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, endNode);

        // A* algorithm main loop
        while (openList.Count > 0)
        {
            Path current = GetLowestFCostNode(openList);
            if (current == endNode)
            {
                return RetracePath(startNode, endNode);
            }

            openList.Remove(current);
            closedList.Add(current);

            // Check each neighbour of the current node
            foreach (var neighbour in GetNeighbours(current))
            {
                if (!neighbour.isWalkable || closedList.Contains(neighbour))
                {
                    continue;
                }

                // Calculate the tentative gCost for the neighbour
                int tentativeGCost = current.gCost + GetDistance(current, neighbour);
                if (tentativeGCost < neighbour.gCost)
                {
                    neighbour.parent = current;
                    neighbour.gCost = tentativeGCost;
                    neighbour.hCost = GetDistance(neighbour, endNode);

                    if (!openList.Contains(neighbour))
                        openList.Add(neighbour);
                }
            }
        }

        return null;
    }

    // Gets the neighbouring nodes of a given node
    private List<Path> GetNeighbours(Path node)
    {
        // Returns a list of walkable neighbouring nodes
        List<Path> neighbours = new List<Path>();
        int[,] directions = new int[,] { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

        // Check all four possible directions (up, down, left, right)
        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int nx = node.x + directions[i, 0];
            int ny = node.y + directions[i, 1];
            if (nx >= 0 && ny >= 0 && nx < grid.GetLength(0) && ny < grid.GetLength(1))
            {
                neighbours.Add(grid[nx, ny]);
            }
        }

        return neighbours;
    }

    // Calculates the Manhattan distance between two nodes
    private int GetDistance(Path a, Path b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    // Gets the node with the lowest fCost from a list
    private Path GetLowestFCostNode(List<Path> list)
    {
        // Returns the node with the lowest fCost from the list
        Path lowest = list[0];
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i].fCost < lowest.fCost)
            {
                lowest = list[i];
            }
        }

        return lowest;
    }

    // Retraces the path from end to start
    private List<Path> RetracePath(Path start, Path end)
    {
        // Returns the path from start to end by following parent nodes
        List<Path> path = new List<Path>();
        Path current = end;

        while (current != start)
        {
            path.Add(current);
            current = current.parent;
        }
        path.Reverse();
        return path;
    }
}
