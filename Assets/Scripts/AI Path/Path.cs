
public class Path
{
    public int x;
    public int y;
    public bool isWalkable;
    public Path parent;
    public int gCost; // Distance from start node
    public int hCost; // Heuristic distance to end node
    public int fCost => gCost + hCost;

    public Path(int x, int y, bool isWalkable)
    {
        this.x = x;
        this.y = y;
        this.isWalkable = isWalkable;
    }
}
