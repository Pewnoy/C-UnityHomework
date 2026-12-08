
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour,
    IPointerEnterHandler,
    IPointerClickHandler,
    IPointerExitHandler
{
    [SerializeField] private MeshRenderer _focus;
    [SerializeField] private MeshRenderer _select;
    [SerializeField] private Color _targetColor = Color.green;

    public event Action<Cell> OnPointerClickEvent;

    public Unit Unit { get; set; }

    public Dictionary<NeighbourType, Cell> Neighbours { get; private set; }
        = new Dictionary<NeighbourType, Cell>();

    public void SetNeighbour(NeighbourType type, Cell cell)
    {
        Neighbours[type] = cell;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_focus != null)
            _focus.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_focus != null)
            _focus.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerClickEvent?.Invoke(this);
    }

    public void SetSelect(Material material)
    {
        if (_select == null || material == null)
            return;

        _select.material = material;
        _select.enabled = true;
    }

    public void SetTargetHighlight()
    {
        if (_select == null)
            return;

        _select.material.color = _targetColor;
        _select.enabled = true;
    }

    public void ResetSelect()
    {
        if (_select != null)
            _select.enabled = false;
    }

    private void Awake()
    {
        if (_focus != null)
            _focus.enabled = false;

        if (_select != null)
            _select.enabled = false;
    }
}
