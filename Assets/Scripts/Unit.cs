using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour,
    IPointerEnterHandler,
    IPointerClickHandler,
    IPointerExitHandler
{
    [SerializeField] private Team _team;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private MeshRenderer _renderer;

    [Header("Hover Colors")]
    [SerializeField] private Color _player1HoverColor = Color.cyan;
    [SerializeField] private Color _player2HoverColor = Color.red;

    [Header("Selection")]
    [SerializeField] private Color _selectedColor = new Color(1f, 0.75f, 0f);

    [Header("Mandatory Capture")]
    [SerializeField]
    private Color _mandatoryCaptureColor =
        new Color(0.6f, 0.2f, 1f);

    [Header("King")]
    [SerializeField] private Color _kingColor = new Color(1f, 0.85f, 0.1f);

    public Cell Cell { get; set; }
    public Team Team => _team;
    public bool IsKing { get; private set; }
    public bool IsMoving => _isMoving;

    public event Action OnMoveEndCallback;

    private Cell _targetCell;
    private bool _isMoving;
    private bool _isHovered;
    private bool _isSelected;
    private bool _isMandatoryCapture;
    private Color _originalColor;

    // Смещение фигуры относительно центра клетки по вертикали.
    private float _cellHeightOffset;

    private void Awake()
    {
        if (_renderer != null)
            _originalColor = _renderer.material.color;
    }

    private void Start()
    {
        if (Cell != null)
        {
            _cellHeightOffset =
                transform.position.y - Cell.transform.position.y;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
        UpdateVisual();

        if (Cell != null)
            Cell.OnPointerEnter(eventData);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Cell?.OnPointerClick(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        UpdateVisual();

        if (Cell != null)
            Cell.OnPointerExit(eventData);
    }

    public void SetSelected(bool selected)
    {
        _isSelected = selected;
        UpdateVisual();
    }

    public void SetMandatoryCaptureHighlight(bool highlighted)
    {
        _isMandatoryCapture = highlighted;
        UpdateVisual();
    }

    public void SetMandatoryCaptureHighlight(Color color)
    {
        _mandatoryCaptureColor = color;
        _isMandatoryCapture = true;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (_renderer == null)
            return;

        if (_isSelected)
            _renderer.material.color = _selectedColor;
        else if (_isMandatoryCapture)
            _renderer.material.color = _mandatoryCaptureColor;
        else if (_isHovered)
            _renderer.material.color = _team == Team.Player1
                ? _player1HoverColor
                : _player2HoverColor;
        else if (IsKing)
            _renderer.material.color = _kingColor;
        else
            _renderer.material.color = _originalColor;
    }

    private Vector3 GetCellPosition(Cell cell)
    {
        Vector3 position = cell.transform.position;
        position.y += _cellHeightOffset;
        return position;
    }

    private void Update()
    {
        if (!_isMoving || _targetCell == null)
            return;

        Vector3 targetPosition = GetCellPosition(_targetCell);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            _moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.001f)
        {
            transform.position = targetPosition;
            _isMoving = false;

            if (Cell != null)
                Cell.Unit = null;

            Cell = _targetCell;
            Cell.Unit = this;

            _targetCell = null;

            OnMoveEndCallback?.Invoke();
        }
    }

    public void Move(Cell cell)
    {
        if (cell == null || _isMoving)
            return;

        if (Cell != null)
        {
            _cellHeightOffset =
                transform.position.y - Cell.transform.position.y;
        }

        _targetCell = cell;
        _isMoving = true;
    }

    public void Promote()
    {
        if (IsKing)
            return;

        IsKing = true;
        transform.localScale *= 1.3f;
        UpdateVisual();
    }
}
