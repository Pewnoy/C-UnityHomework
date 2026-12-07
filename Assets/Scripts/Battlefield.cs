using UnityEngine;

public class Battlefield : MonoBehaviour
{
    private Cell[] _cells;

    private void Awake()
    {
        _cells = FindObjectsOfType<Cell>();
        FindNeighbours();
    }

    private void FindNeighbours()
    {
        foreach (Cell cell in _cells)
        {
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

    private void SetNeighbour(Cell cell, NeighbourType type, Vector3 offset)
    {
        Vector3 targetPosition = cell.transform.position + offset;

        foreach (Cell neighbour in _cells)
        {
            if (neighbour == cell)
                continue;

            if (Vector3.Distance(neighbour.transform.position, targetPosition) < 0.01f)
            {
                cell.SetNeighbour(type, neighbour);
                return;
            }
        }
    }
}