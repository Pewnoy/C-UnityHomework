using System.Collections.Generic;
using UnityEngine;

public class CaptureMoveFinder
{
    private readonly Cell[] _cells;

    private static readonly Vector3[] Directions =
    {
        new Vector3(1f, 0f, 1f),
        new Vector3(1f, 0f, -1f),
        new Vector3(-1f, 0f, 1f),
        new Vector3(-1f, 0f, -1f)
    };

    public CaptureMoveFinder(Cell[] cells)
    {
        _cells = cells;
    }

    public List<CaptureMove> FindCaptures(Team team)
    {
        List<CaptureMove> captures = new List<CaptureMove>();

        if (_cells == null)
            return captures;

        foreach (Cell cell in _cells)
        {
            Unit unit = cell.Unit;

            if (unit == null || unit.Team != team || unit.Cell == null)
                continue;

            FindCapturesForUnit(unit, captures);
        }

        return captures;
    }

    public List<CaptureMove> FindCapturesForUnit(Unit unit)
    {
        List<CaptureMove> captures = new List<CaptureMove>();

        if (unit == null || unit.Cell == null)
            return captures;

        FindCapturesForUnit(unit, captures);
        return captures;
    }

    private void FindCapturesForUnit(
        Unit unit,
        List<CaptureMove> captures)
    {
        if (unit.IsKing)
            FindKingCaptures(unit, captures);
        else
            FindRegularCaptures(unit, captures);
    }

    private void FindRegularCaptures(
        Unit unit,
        List<CaptureMove> captures)
    {
        Vector3 start = unit.Cell.transform.position;

        foreach (Vector3 direction in Directions)
        {
            Cell victimCell = FindCell(start + direction);
            Cell targetCell = FindCell(start + direction * 2f);

            if (victimCell == null || targetCell == null)
                continue;

            if (victimCell.Unit == null || targetCell.Unit != null)
                continue;

            if (victimCell.Unit.Team == unit.Team)
                continue;

            captures.Add(
                new CaptureMove(unit, targetCell, victimCell.Unit));
        }
    }

    private void FindKingCaptures(
        Unit unit,
        List<CaptureMove> captures)
    {
        Vector3 start = unit.Cell.transform.position;

        foreach (Vector3 direction in Directions)
        {
            Unit victim = null;

            for (int distance = 1; distance < 8; distance++)
            {
                Cell cell = FindCell(start + direction * distance);

                if (cell == null)
                    break;

                if (cell.Unit == null)
                {
                    if (victim != null)
                    {
                        captures.Add(
                            new CaptureMove(unit, cell, victim));
                    }

                    continue;
                }

                if (cell.Unit.Team == unit.Team || victim != null)
                    break;

                victim = cell.Unit;
            }
        }
    }

    private Cell FindCell(Vector3 position)
    {
        if (_cells == null)
            return null;

        foreach (Cell cell in _cells)
        {
            Vector3 cellPosition = cell.transform.position;

            if (Mathf.Abs(cellPosition.x - position.x) < 0.05f &&
                Mathf.Abs(cellPosition.z - position.z) < 0.05f)
            {
                return cell;
            }
        }

        return null;
    }
}
