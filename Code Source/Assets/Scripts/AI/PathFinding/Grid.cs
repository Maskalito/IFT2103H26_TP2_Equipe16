using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class Grid : MonoBehaviour
{
    public Transform gridPosition;
    public Vector2 worldSize;
    public float nodeRadius = 0.3f;
    public LayerMask unwalkableMask;

    [Header("Wall Avoidance")]
    [SerializeField] private float wallPenaltyMultiplier = 20f;
    [SerializeField] private int wallCheckRadius = 2;

    public Node[,] grid;
    public List<Node> path;

    private float nodeDiameter;
    public int gridSizeX, gridSizeY;

    public bool IsReady => grid != null && gridSizeX > 0 && gridSizeY > 0;


    void Awake()
    {
        nodeDiameter = nodeRadius * 2;
        CreateGrid();
    }

    public void CreateGrid()
    {
        gridSizeX = Mathf.RoundToInt(worldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(worldSize.y / nodeDiameter);

        grid = new Node[gridSizeX, gridSizeY];

        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeY; j++)
            {
                Vector3 nodeWorldPosition = new(
                    gridPosition.position.x - worldSize.x / 2 + i * nodeDiameter + nodeRadius,
                    gridPosition.position.y,
                    gridPosition.position.z - worldSize.y / 2 + j * nodeDiameter + nodeRadius
                );

                bool walkable = !Physics.CheckSphere(nodeWorldPosition, nodeRadius, unwalkableMask);
                grid[i, j] = new Node(walkable, nodeWorldPosition, i, j);
            }
        }

        CalculateWallPenalties();
    }

    private void CalculateWallPenalties()
    {
        for (int i = 0; i < gridSizeX; i++)
        {
            for (int j = 0; j < gridSizeY; j++)
            {
                if (!grid[i, j].walkable) continue;

                float penalty = 0f;
                for (int x = -wallCheckRadius; x <= wallCheckRadius; x++)
                {
                    for (int y = -wallCheckRadius; y <= wallCheckRadius; y++)
                    {
                        if (x == 0 && y == 0) continue;

                        int checkX = i + x;
                        int checkY = j + y;

                        if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
                        {
                            if (!grid[checkX, checkY].walkable)
                            {
                                float distance = Mathf.Sqrt(x * x + y * y);
                                penalty += wallPenaltyMultiplier / distance;
                            }
                        }
                    }
                }

                grid[i, j].wallPenalty = penalty;
            }
        }
    }

    public Node NodeFromWorldPoint(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt((worldPosition.x - gridPosition.position.x + worldSize.x / 2) / nodeDiameter);
        int y = Mathf.RoundToInt((worldPosition.z - gridPosition.position.z + worldSize.y / 2) / nodeDiameter);

        x = Mathf.Clamp(x, 0, gridSizeX - 1);
        y = Mathf.Clamp(y, 0, gridSizeY - 1);

        return grid[x, y];
    }

    public Node[] GetNeighbours(Node node)
    {
        List<Node> neighbours = new();

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0) continue;

                int checkX = node.gridX + i;
                int checkY = node.gridY + j;

                if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY)
                {
                    neighbours.Add(grid[checkX, checkY]);
                }
            }
        }
        return neighbours.ToArray();
    }

    void OnDrawGizmos()
    {
        if (gridPosition != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(gridPosition.position, new Vector3(worldSize.x, 0.5f, worldSize.y));
        }

        if (grid != null)
        {
            foreach (Node node in grid)
            {
                bool isPath = path != null && path.Contains(node);
                if (isPath)
                {
                    Gizmos.color = new Color(0, 0, 1, 0.8f);
                }
                else
                {
                    Gizmos.color = node.walkable ? new Color(0, 1, 0, 0.3f) : new Color(1, 0, 0, 0.3f);
                }
                Gizmos.DrawCube(node.worldPosition, Vector3.one * (nodeDiameter - 0.1f));
            }

            if (path != null && path.Count > 1)
            {
                Gizmos.color = Color.cyan;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    Gizmos.DrawLine(path[i].worldPosition, path[i + 1].worldPosition);
                }
            }
        }
    }
}

