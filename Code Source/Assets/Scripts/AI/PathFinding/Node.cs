using UnityEngine;

public class Node
{
    public bool walkable;
    public Vector3 worldPosition;
    public int gridX;
    public int gridY;
    public float gCost = float.MaxValue;
    public float hCost;
    public float wallPenalty;
    public Node parent;

    public Node(bool walkable, Vector3 worldPosition, int gridX, int gridY, float wallPenalty = 0f)
    {
        this.walkable = walkable;
        this.worldPosition = worldPosition;
        this.gridX = gridX;
        this.gridY = gridY;
        this.wallPenalty = wallPenalty;
    }

    public float FCost => gCost + hCost;
}