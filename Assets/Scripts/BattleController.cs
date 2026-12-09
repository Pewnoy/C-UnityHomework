
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BattleController : MonoBehaviour
{
    [SerializeField] private CellManager _cellManager;
    [SerializeField] private GameInstaller _gameInstaller;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private Battlefield _battlefield;
    [SerializeField] private TurnPanelController _turnPanelController;

    [Header("Mandatory Capture")]
    [SerializeField]
    private Color _mandatoryCaptureColor = new Color(0.6f, 0.2f, 1f);

    private Unit _selectedUnit;
    private Unit _unitToCapture;
    private Cell _targetCell;

    private Team _currentTeam = Team.Player1;
    private Cell[] _cells;

    private CaptureMoveFinder _captureMoveFinder;

    private List<CaptureMove> _mandatoryCaptures =
        new List<CaptureMove>();

    private List<Cell> _highlightedCells =
        new List<Cell>();

    private List<Cell> _moveHighlightedCells =
        new List<Cell>();

    private List<Unit> _highlightedUnits =
        new List<Unit>();

    private bool _isCaptureSequence;

    private void Start()
    {
        if (_battlefield != null)
        {
            _cells = _battlefield.Cells;
            _captureMoveFinder = new CaptureMoveFinder(_cells);
        }

        if (_gameInstaller != null && _gameInstaller.Controls != null)
        {
            _gameInstaller.Controls.Game.Cancel.performed += OnCancel;
            _gameInstaller.Controls.Game.Confirm.performed += OnConfirm;
        }

        if (_turnPanelController != null)
            _turnPanelController.UpdateTurn(_currentTeam);

        RefreshMandatoryCaptures();
    }

    private void OnDestroy()
    {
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
        if (_isCaptureSequence)
            return;

        if (_playerController != null &&
            _playerController.IsProcessingMove)
            return;

        if (_selectedUnit == null || _selectedUnit.IsMoving)
            return;

        _selectedUnit.SetSelected(false);

        if (_targetCell != null)
            _targetCell.ResetSelect();

        ClearMoveHighlights();

        _selectedUnit = null;
        _targetCell = null;
        _unitToCapture = null;

        RefreshMandatoryCaptures();
    }

    private void OnConfirm(InputAction.CallbackContext context)
    {
        if (_playerController != null &&
            _playerController.IsProcessingMove)
            return;

        if (_selectedUnit == null || _targetCell == null)
            return;

        if (_selectedUnit.IsMoving)
            return;

        if (_mandatoryCaptures.Count > 0)
        {
            CaptureMove mandatoryMove =
                FindMandatoryCapture(_selectedUnit, _targetCell);

            if (mandatoryMove == null)
                return;

            _unitToCapture = mandatoryMove.Victim;
        }
        else if (!CanMove(_selectedUnit, _targetCell))
        {
            return;
        }

        ClearMoveHighlights();

        _selectedUnit.OnMoveEndCallback += OnMoveCompleted;

        if (_playerController != null)
        {
            _playerController.ExecuteCommand(
                new MoveUnitCommand(_selectedUnit), _targetCell);

            _playerController.BeginMove();
        }
        else
        {
            _selectedUnit.Move(_targetCell);
        }
    }

    private void HandleCellClicked(Cell cell)
    {
        if (cell == null)
            return;

        if (_playerController != null &&
            _playerController.IsProcessingMove)
            return;

        if (_selectedUnit != null && _selectedUnit.IsMoving)
            return;

        if (_isCaptureSequence)
        {
            if (cell.Unit != null)
                return;

            SelectTargetCell(cell);
            return;
        }

        if (_selectedUnit == null)
        {
            RefreshMandatoryCaptures();
            SelectUnit(cell);
            return;
        }

        if (cell.Unit != null)
        {
            if (cell.Unit.Team == _currentTeam)
            {
                if (_mandatoryCaptures.Count > 0 &&
                    !HasMandatoryCapture(cell.Unit))
                    return;

                _selectedUnit.SetSelected(false);

                if (_targetCell != null)
                    _targetCell.ResetSelect();

                ClearMoveHighlights();

                _selectedUnit = cell.Unit;
                _selectedUnit.SetSelected(true);
                _targetCell = null;
                _unitToCapture = null;

                HighlightLegalMovesForUnit(_selectedUnit);
            }

            return;
        }

        SelectTargetCell(cell);
    }


    private void SelectTargetCell(Cell cell)
    {
        if (_selectedUnit == null || cell == null)
            return;

        if (_mandatoryCaptures.Count > 0)
        {
            if (FindMandatoryCapture(_selectedUnit, cell) == null)
                return;
        }
        else if (!CanMove(_selectedUnit, cell))
        {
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

        if (_mandatoryCaptures.Count > 0 &&
            !HasMandatoryCapture(cell.Unit))
            return;

        _selectedUnit = cell.Unit;

        if (_playerController != null)
        {
            _playerController.ExecuteCommand(
                new SelectUnitCommand(_currentTeam), cell);
        }
        else
        {
            _selectedUnit.SetSelected(true);
        }

        _targetCell = null;
        _unitToCapture = null;

        HighlightLegalMovesForUnit(_selectedUnit);
    }

    private void HighlightLegalMovesForUnit(Unit unit)
    {
        ClearMoveHighlights();

        if (unit == null)
            return;

        if (_mandatoryCaptures.Count > 0)
        {
            HighlightCapturesForUnit(unit);
            return;
        }

        if (_cells == null)
            return;

        foreach (Cell cell in _cells)
        {
            if (CanMove(unit, cell))
            {
                cell.SetTargetHighlight();
                _moveHighlightedCells.Add(cell);
            }
        }

        _unitToCapture = null;
    }

    private void ClearMoveHighlights()
    {
        foreach (Cell cell in _moveHighlightedCells)
        {
            if (cell != null && cell != _targetCell)
                cell.ResetSelect();
        }

        _moveHighlightedCells.Clear();
    }

    private void RefreshMandatoryCaptures()
    {
        ClearMoveHighlights();
        ClearMandatoryHighlights();
        _mandatoryCaptures.Clear();

        if (_captureMoveFinder == null)
            return;

        _mandatoryCaptures =
            _captureMoveFinder.FindCaptures(_currentTeam);

        foreach (CaptureMove move in _mandatoryCaptures)
        {
            if (!_highlightedUnits.Contains(move.Attacker))
            {
                move.Attacker.SetMandatoryCaptureHighlight(
                    _mandatoryCaptureColor);

                _highlightedUnits.Add(move.Attacker);
            }

            if (!_highlightedCells.Contains(move.Target))
            {
                move.Target.SetTargetHighlight();
                _highlightedCells.Add(move.Target);
            }
        }
    }

    private void HighlightCapturesForUnit(Unit unit)
    {
        ClearMandatoryHighlights();

        foreach (CaptureMove move in _mandatoryCaptures)
        {
            if (move.Attacker != unit)
                continue;

            if (!_highlightedCells.Contains(move.Target))
            {
                move.Target.SetTargetHighlight();
                _highlightedCells.Add(move.Target);
            }
        }
    }

    private void ClearMandatoryHighlights()
    {
        foreach (Cell cell in _highlightedCells)
        {
            if (cell != _targetCell)
                cell.ResetSelect();
        }

        _highlightedCells.Clear();

        foreach (Unit unit in _highlightedUnits)
        {
            if (unit != null)
                unit.SetMandatoryCaptureHighlight(false);
        }

        _highlightedUnits.Clear();
    }

    private bool HasMandatoryCapture(Unit unit)
    {
        foreach (CaptureMove move in _mandatoryCaptures)
        {
            if (move.Attacker == unit)
                return true;
        }

        return false;
    }

    private CaptureMove FindMandatoryCapture(Unit unit, Cell target)
    {
        foreach (CaptureMove move in _mandatoryCaptures)
        {
            if (move.Attacker == unit && move.Target == target)
                return move;
        }

        return null;
    }

    private bool CanMove(Unit unit, Cell target)
    {
        _unitToCapture = null;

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

        _unitToCapture = middleCell.Unit;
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

        _unitToCapture = enemy;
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
                return cell;
        }

        return null;
    }

    private void OnMoveCompleted()
    {
        if (_selectedUnit == null)
            return;

        _selectedUnit.OnMoveEndCallback -= OnMoveCompleted;

        bool captured = _unitToCapture != null;

        if (captured)
        {
            if (_unitToCapture.Cell != null)
                _unitToCapture.Cell.Unit = null;

            Destroy(_unitToCapture.gameObject);
            _unitToCapture = null;
        }

        ClearMoveHighlights();

        if (!_selectedUnit.IsKing)
        {
            bool reachedEdge = _currentTeam == Team.Player1
                ? !_selectedUnit.Cell.Neighbours.ContainsKey(NeighbourType.Right)
                : !_selectedUnit.Cell.Neighbours.ContainsKey(NeighbourType.Left);

            if (reachedEdge)
                _selectedUnit.Promote();
        }

        if (_targetCell != null)
            _targetCell.ResetSelect();

        _targetCell = null;

        if (captured && _captureMoveFinder != null)
        {
            List<CaptureMove> continuation =
                _captureMoveFinder.FindCapturesForUnit(_selectedUnit);

            if (continuation.Count > 0)
            {
                _isCaptureSequence = true;
                _mandatoryCaptures = continuation;

                HighlightCapturesForUnit(_selectedUnit);

                if (_playerController != null)
                    _playerController.CompleteMove();

                return;
            }
        }

        _isCaptureSequence = false;

        _selectedUnit.SetSelected(false);
        _selectedUnit = null;

        _currentTeam = _currentTeam == Team.Player1
            ? Team.Player2
            : Team.Player1;

        if (_turnPanelController != null)
            _turnPanelController.UpdateTurn(_currentTeam);

        if (_playerController != null)
            _playerController.CompleteMove();

        RefreshMandatoryCaptures();
    }
}
