using UnityEngine;
using System;

public class GridView3D : MonoBehaviour
{
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private GameObject cluePrefab;
    [SerializeField] private float spacing = 1.1f;

    private CellView3D[,] cellViews;
    private ClueView3D[] rowClues;
    private ClueView3D[] colClues;

    public void CreateGrid(int width, int height, int[] rowCounts, int[] colCounts, Action<int, int, ClickType> onCellClickCallback)
    {
        cellViews = new CellView3D[width, height];
        rowClues = new ClueView3D[height];
        colClues = new ClueView3D[width];

        // 1. 生成格子 (X-Y 平面)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector3 pos = new Vector3(x * spacing, y * spacing, 0);
                GameObject go = Instantiate(cellPrefab, pos, Quaternion.identity, transform);
                CellView3D cellView = go.GetComponent<CellView3D>();
                cellView.Init(x, y);
                cellView.UpdateVisual(CellState.Empty);
                cellView.OnCellClicked += onCellClickCallback;
                cellViews[x, y] = cellView;
            }
        }

        // 2. 生成行数字 (左侧，x = -1)
        for (int y = 0; y < height; y++)
        {
            Vector3 pos = new Vector3(-1 * spacing, y * spacing, 0);
            GameObject go = Instantiate(cluePrefab, pos, Quaternion.identity, transform);
            ClueView3D clueView = go.GetComponent<ClueView3D>();
            clueView.Init(rowCounts[y]);
            rowClues[y] = clueView;
        }

        // 3. 生成列数字 (上方，y = height)
        for (int x = 0; x < width; x++)
        {
            Vector3 pos = new Vector3(x * spacing, height * spacing, 0);
            GameObject go = Instantiate(cluePrefab, pos, Quaternion.identity, transform);
            ClueView3D clueView = go.GetComponent<ClueView3D>();
            clueView.Init(colCounts[x]);
            colClues[x] = clueView;
        }
    }

    public void UpdateCell(int x, int y, CellState state)
    {
        cellViews[x, y].UpdateVisual(state);
    }

    public void UpdateRowClue(int y, bool isCompleted)
    {
        rowClues[y].SetCompleted(isCompleted);
    }

    public void UpdateColClue(int x, bool isCompleted)
    {
        colClues[x].SetCompleted(isCompleted);
    }
}