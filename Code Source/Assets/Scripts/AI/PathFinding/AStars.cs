using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AStars : MonoBehaviour
{
    public Grid grid;

    private const int MAX_ITERATIONS = 1000;

    private Node _startNode;
    private Node _targetNode;
    private Node[] _openSet;
    private Node[] _closedSet;
    private int _worldSize;

    public List<Node> FindPath(Vector3 StartPos, Vector3 TargetPos)
    {
        _worldSize = grid.gridSizeX * grid.gridSizeY;
        _startNode = grid.NodeFromWorldPoint(StartPos);
        _targetNode = grid.NodeFromWorldPoint(TargetPos);

        if (!_targetNode.walkable)
        {
            Node nearestWalkable = FindNearestWalkableNode(_targetNode);
            if (nearestWalkable == null)
                return new List<Node>();
            _targetNode = nearestWalkable;
        }

        if (!_startNode.walkable)
            return new List<Node>();

        _openSet = new Node[_worldSize];
        _closedSet = new Node[_worldSize];

        _startNode.gCost = 0;
        _startNode.hCost = GetDistance(_startNode, _targetNode);

        _openSet[0] = _startNode;

        int iterations = 0;

        while (_openSet.Any(n => n != null))
        {
            iterations++;
            if (iterations > MAX_ITERATIONS)
                return new List<Node>();

            Node currentNode = _openSet.First(n => n != null);
            for (int i = 0; i < _openSet.Length; i++)
            {
                if (_openSet[i] != null && _openSet[i].FCost < currentNode.FCost)
                {
                    currentNode = _openSet[i];
                }
            }

            if (currentNode == _targetNode)
            {
                return RetracePath(_startNode, _targetNode);
            }

            int index = System.Array.IndexOf(_openSet, currentNode);
            _openSet[index] = null;

            int closedIndex = System.Array.IndexOf(_closedSet, null);
            if (closedIndex == -1)
                return new List<Node>();

            _closedSet[closedIndex] = currentNode;

            Node[] neighbours = grid.GetNeighbours(currentNode);

            foreach (Node node in neighbours)
            {
                if (!node.walkable || _closedSet.Contains(node)) continue;

                if (IsDiagonalBlocked(currentNode, node)) continue;

                float newGCost = currentNode.gCost + GetDistance(currentNode, node) + node.wallPenalty;

                if (newGCost < node.gCost || !_openSet.Contains(node))
                {
                    node.gCost = newGCost;
                    node.hCost = GetDistance(node, _targetNode);
                    node.parent = currentNode;

                    if (!_openSet.Contains(node))
                    {
                        int emptyIndex = System.Array.IndexOf(_openSet, null);
                        if (emptyIndex != -1)
                            _openSet[emptyIndex] = node;
                    }
                }
            }
        }

        return new List<Node>();
    }

    Node FindNearestWalkableNode(Node target)
    {
        Node[] neighbours = grid.GetNeighbours(target);
        foreach (Node neighbour in neighbours)
        {
            if (neighbour.walkable)
                return neighbour;
        }

        foreach (Node neighbour in neighbours)
        {
            Node[] secondLevel = grid.GetNeighbours(neighbour);
            foreach (Node n in secondLevel)
            {
                if (n.walkable)
                    return n;
            }
        }

        return null;
    }

    List<Node> RetracePath(Node startNode, Node endNode)
    {
        List<Node> path = new List<Node>();
        Node currentNode = endNode;

        int maxPathLength = 1000;
        int count = 0;

        while (currentNode != startNode && count < maxPathLength)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
            count++;

            if (currentNode == null)
                return new List<Node>();
        }

        path.Reverse();
        return path;
    }

    float GetDistance(Node a, Node b)
    {
        int dstX = Mathf.Abs(a.gridX - b.gridX);
        int dstY = Mathf.Abs(a.gridY - b.gridY);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }

    bool IsDiagonalBlocked(Node from, Node to)
    {
        int dx = to.gridX - from.gridX;
        int dy = to.gridY - from.gridY;

        if (Mathf.Abs(dx) != 1 || Mathf.Abs(dy) != 1)
            return false;

        Node adjacentX = grid.grid[from.gridX + dx, from.gridY];
        Node adjacentY = grid.grid[from.gridX, from.gridY + dy];

        return !adjacentX.walkable || !adjacentY.walkable;
    }
}
