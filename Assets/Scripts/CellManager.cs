using System;
using UnityEngine;

public class CellManager : MonoBehaviour
{
    [SerializeField] private Battlefield _battlefield; public event Action<Cell> OnCellClicked;

    private Cell[] _cells;
    private Unit[] _units;

    private void Start()
    {
        if (_battlefield == null)
        {
            Debug.LogError("CellManager: Battlefield не назначен!");
            return;
        }

        _cells = _battlefield.Cells;
        _units = FindObjectsOfType<Unit>();

        InitializeUnits();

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
