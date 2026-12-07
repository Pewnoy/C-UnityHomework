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

    public Cell Cell { get; set; }
    public Team Team => _team;
    public bool IsKing { get; private set; }

    public event Action OnMoveEndCallback;

    private Cell _targetCell;
    private bool _isMoving;

    public bool IsMoving => _isMoving;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Cell?.OnPointerEnter(eventData);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Cell?.OnPointerClick(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Cell?.OnPointerExit(eventData);
    }

    private void Update()
    {
        if (!_isMoving || _targetCell == null)
            return;

        Vector3 targetPosition =
            _targetCell.transform.position + Vector3.up * 0.75f;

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

        _targetCell = cell;
        _isMoving = true;
    }

    public void Promote()
    {
        IsKing = true;
        transform.localScale *= 1.3f;
    }
}