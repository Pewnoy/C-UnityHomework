
using UnityEngine;
using UnityEngine.InputSystem;

public class BattleController : MonoBehaviour
{
    [SerializeField] private CellManager _cellManager;
    [SerializeField] private GameInstaller _gameInstaller;

    private Unit _selectedUnit;
    private Cell _targetCell;

    private Team _currentTeam = Team.Player1;
    private Cell[] _cells;

    private void Start()
    {
        _cells = FindObjectsOfType<Cell>();

        if (_gameInstaller != null && _gameInstaller.Controls != null)
        {
            _gameInstaller.Controls.Game.Cancel.performed += OnCancel;
            _gameInstaller.Controls.Game.Confirm.performed += OnConfirm;
        }
    }

    private void OnDestroy()
    {
        if (_cellManager != null)
            _cellManager.OnCellClicked -= HandleCellClicked;

        if (_gameInstaller != null && _gameInstaller.Controls != null)
        {
            _gameInstaller.Controls.Game.Cancel.performed -= OnCancel;
            _gameInstaller.Controls.Game.Confirm.performed -= OnConfirm;
        }
    }

    private void OnEnable()
    {
        if (_cellManager != null)
            _cellManager.OnCellClicked += HandleCellClicked;
    }

    private void OnDisable()
    {
        if (_cellManager != null)
            _cellManager.OnCellClicked -= HandleCellClicked;
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        if (_selectedUnit != null && !_selectedUnit.IsMoving)
        {
            _selectedUnit.SetSelected(false);

            if (_targetCell != null)
                _targetCell.ResetSelect();

            _selectedUnit = null;
            _targetCell = null;
        }
    }

    private void OnConfirm(InputAction.CallbackContext context)
    {
        if (_selectedUnit == null || _targetCell == null)
            return;

        if (_selectedUnit.IsMoving)
            return;

        if (!CanMove(_selectedUnit, _targetCell))
            return;

        _selectedUnit.OnMoveEndCallback += OnMoveCompleted;
        _selectedUnit.Move(_targetCell);
    }

    private void HandleCellClicked(Cell cell)
    {
        if (_selectedUnit != null && _selectedUnit.IsMoving)
            return;

        if (_selectedUnit == null)
        {
            SelectUnit(cell);
            return;
        }

        if (cell.Unit != null)
        {
            if (cell.Unit.Team == _currentTeam)
            {
                _selectedUnit.SetSelected(false);

                if (_targetCell != null)
                    _targetCell.ResetSelect();

                _selectedUnit = cell.Unit;
                _selectedUnit.SetSelected(true);
                _targetCell = null;
            }

            return;
        }

        if (_targetCell != null)
            _targetCell.ResetSelect();

        _targetCell = cell;
        _targetCell.SetTargetHighlight();
    }

    private void SelectUnit(Cell cell)
    {
        if (cell.Unit == null || cell.Unit.Team != _currentTeam)
            return;

        _selectedUnit = cell.Unit;
        _selectedUnit.SetSelected(true);
        _targetCell = null;
    }

    private bool CanMove(Unit unit, Cell target)
    {
        if (unit.Cell == null || target == null || target.Unit != null)
            return false;

        return unit.IsKing
            ? CanKingMove(unit, target)
            : CanRegularMove(unit, target);
    }

    private bool CanRegularMove(Unit unit, Cell target)
    {
        Vector3 start = unit.Cell.transform.position;
        Vector3 end = target.transform.position;

        float dx = end.x - start.x;
        float dz = end.z - start.z;

        if (Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dz)) > 0.05f)
            return false;

        int steps = Mathf.RoundToInt(Mathf.Abs(dx));

        if (steps != 1 && steps != 2)
            return false;

        if (steps == 1)
        {
            float direction = unit.Team == Team.Player1 ? 1f : -1f;
            return Mathf.Sign(dx) == direction;
        }

        Vector3 middlePosition = (start + end) / 2f;
        Cell middleCell = FindCellAtPosition(middlePosition);

        if (middleCell == null || middleCell.Unit == null)
            return false;

        if (middleCell.Unit.Team == unit.Team)
            return false;

        Unit enemy = middleCell.Unit;
        enemy.Cell.Unit = null;
        Destroy(enemy.gameObject);

        return true;
    }

    private bool CanKingMove(Unit unit, Cell target)
    {
        Vector3 start = unit.Cell.transform.position;
        Vector3 end = target.transform.position;

        float dx = end.x - start.x;
        float dz = end.z - start.z;

        if (Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dz)) > 0.05f)
            return false;

        int steps = Mathf.RoundToInt(Mathf.Abs(dx));

        if (steps < 1)
            return false;

        Vector3 step = new Vector3(
            Mathf.Sign(dx),
            0f,
            Mathf.Sign(dz));

        Unit enemy = null;

        for (int i = 1; i < steps; i++)
        {
            Cell cell = FindCellAtPosition(start + step * i);

            if (cell == null)
                return false;

            if (cell.Unit == null)
                continue;

            if (cell.Unit.Team == unit.Team || enemy != null)
                return false;

            enemy = cell.Unit;
        }

        if (enemy != null)
        {
            enemy.Cell.Unit = null;
            Destroy(enemy.gameObject);
        }

        return true;
    }

    private Cell FindCellAtPosition(Vector3 position)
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

    private void OnMoveCompleted()
    {
        _selectedUnit.OnMoveEndCallback -= OnMoveCompleted;

        if (!_selectedUnit.IsKing)
        {
            bool reachedEdge = _currentTeam == Team.Player1
                ? !_selectedUnit.Cell.Neighbours.ContainsKey(NeighbourType.Right)
                : !_selectedUnit.Cell.Neighbours.ContainsKey(NeighbourType.Left);

            if (reachedEdge)
                _selectedUnit.Promote();
        }

        _selectedUnit.SetSelected(false);

        if (_targetCell != null)
            _targetCell.ResetSelect();

        _selectedUnit = null;
        _targetCell = null;

        _currentTeam = _currentTeam == Team.Player1
            ? Team.Player2
            : Team.Player1;
    }
}
