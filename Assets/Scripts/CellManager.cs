using System;
using UnityEngine;

public class CellManager : MonoBehaviour
{
    public event Action<Cell> OnCellClicked;

    private Cell[] _cells;
    private Unit[] _units;

    private void Start()
    {
        _cells = FindObjectsOfType<Cell>();
        _units = FindObjectsOfType<Unit>();

        InitializeUnits();
        FindNeighbours();

        foreach (Cell cell in _cells)
            cell.OnPointerClickEvent += HandleCellClicked;
    }

    private void InitializeUnits()
    {
        foreach (Unit unit in _units)
        {
            foreach (Cell cell in _cells)
            {
                Vector3 unitPosition = unit.transform.position;
                Vector3 cellPosition = cell.transform.position;

                if (Mathf.Abs(unitPosition.x - cellPosition.x) < 0.1f &&
                    Mathf.Abs(unitPosition.z - cellPosition.z) < 0.1f)
                {
                    unit.Cell = cell;
                    cell.Unit = unit;
                    break;
                }
            }
        }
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

    private void HandleCellClicked(Cell cell)
    {
        OnCellClicked?.Invoke(cell);
    }

    private void OnDestroy()
    {
        if (_cells == null)
            return;

        foreach (Cell cell in _cells)
            cell.OnPointerClickEvent -= HandleCellClicked;
    }
}