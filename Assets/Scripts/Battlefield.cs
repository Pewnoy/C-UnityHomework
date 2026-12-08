
using UnityEngine;

public class Battlefield : MonoBehaviour
{
    private Cell[] _cells;

    public Cell[] Cells => _cells;

    private void Awake()
    {
        _cells = GetComponentsInChildren<Cell>();
        FindNeighbours();
    }

    private void FindNeighbours()
    {
        foreach (Cell cell in _cells)
        {
            cell.Neighbours.Clear();

            SetNeighbour(cell, NeighbourType.Top, Vector3.forward);
            SetNeighbour(cell, NeighbourType.Bottom, Vector3.back);
            SetNeighbour(cell, NeighbourType.Left, Vector3.left);
            SetNeighbour(cell, NeighbourType.Right, Vector3.right);

            SetNeighbour(cell, NeighbourType.TopLeft, Vector3.forward + Vector3.left);
            SetNeighbour(cell, NeighbourType.TopRight, Vector3.forward + Vector3.right);
            SetNeighbour(cell, NeighbourType.BottomLeft, Vector3.back + Vector3.left);
            SetNeighbour(cell, NeighbourType.BottomRight, Vector3.back + Vector3.right);
        }
    }

    private void SetNeighbour(Cell cell, NeighbourType type, Vector3 direction)
    {
        Cell closestCell = null;
        float closestDistance = float.MaxValue;

        foreach (Cell neighbour in _cells)
        {
            if (neighbour == cell)
                continue;

            Vector3 difference = neighbour.transform.position - cell.transform.position;
            difference.y = 0f;

            if (difference.sqrMagnitude < 0.001f)
                continue;

            Vector3 normalizedDifference = difference.normalized;
            Vector3 normalizedDirection = direction.normalized;

            if (Vector3.Dot(normalizedDifference, normalizedDirection) < 0.99f)
                continue;

            float distance = difference.sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestCell = neighbour;
            }
        }

        if (closestCell != null)
            cell.SetNeighbour(type, closestCell);
    }
}
