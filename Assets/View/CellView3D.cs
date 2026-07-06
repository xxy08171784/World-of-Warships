using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class CellView3D : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject emptyVisual;
    [SerializeField] private GameObject waterVisual;
    [SerializeField] private GameObject shipVisual;

    public int X { get; private set; }
    public int Y { get; private set; }

    public event Action<int, int, ClickType> OnCellClicked;

    public void Init(int posX, int posY)
    {
        X = posX;
        Y = posY;
    }

    public void UpdateVisual(CellState state)
    {
        emptyVisual.SetActive(state == CellState.Empty);
        waterVisual.SetActive(state == CellState.Water);
        shipVisual.SetActive(state == CellState.Ship);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"[1.物理点击] 点击了格子: {X}, {Y}");

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log("[2.事件发出] 正在发送左键点击事件...");
            OnCellClicked?.Invoke(X, Y, ClickType.LeftClick);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("[2.事件发出] 正在发送右键点击事件...");
            OnCellClicked?.Invoke(X, Y, ClickType.RightClick);
        }
    }
}