using UnityEngine;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    [SerializeField] private GridView3D gridView;

    private GameModel model;

    private void Start()
    {
        // 1. 创建测试关卡 (按图片第一页示例：6x6 网格)
        LevelData levelData = CreateTestLevel();

        // 2. 实例化模型
        model = new GameModel(levelData);

        // 3. 订阅事件 (观察者模式)
        model.OnCellStateChanged += OnModelCellStateChanged;
        model.OnGameWon += OnGameWon;

        // 4. 生成 3D 棋盘与数字
        gridView.CreateGrid(model.Width, model.Height, model.RowCounts, model.ColCounts, OnUserClickedCell);

        // 5. 初始同步：这会使自动生成的 0 行水域和初始提示片断瞬间更新到画面中
        for (int x = 0; x < model.Width; x++)
        {
            for (int y = 0; y < model.Height; y++)
            {
                CellState state = model.GetCellState(x, y);
                gridView.UpdateCell(x, y, state);
            }
        }

        // 6. 初始化行列提示颜色
        for (int y = 0; y < model.Height; y++) UpdateRowClueColor(y);
        for (int x = 0; x < model.Width; x++) UpdateColClueColor(x);
    }

    private LevelData CreateTestLevel()
    {
        int width = 6;
        int height = 6;

        // 对应您原图中左侧数字和上方数字：
        int[] rowCounts = { 2, 0, 4, 1, 1, 2 }; // 左侧自下而上的数字 (索引0对应最底层)
        int[] colCounts = { 1, 3, 1, 2, 3, 0 }; // 上方自左往右的数字

        // 配置初始提示（按图片中第1页已标出的潜艇圆点）
        List<HintData> hints = new List<HintData>
        {
            // 在 (1, 4) 位置初始化一个潜艇（圆点）提示
            new HintData(1, 4, HintType.Submarine)
        };

        // 关卡要求的全部战舰清单：[战舰长度, 数量]
        Dictionary<int, int> inventory = new Dictionary<int, int>
        {
            { 3, 1 }, // 1 艘 3格战舰
            { 2, 2 }, // 2 艘 2格战舰
            { 1, 3 }  // 3 艘 1格战舰
        };

        return new LevelData(width, height, rowCounts, colCounts, hints, inventory);
    }

    private void OnUserClickedCell(int x, int y, ClickType clickType)
    {
        if (model.IsCellLocked(x, y)) return;

        CellState currentState = model.GetCellState(x, y);
        CellState newState = currentState;

        if (clickType == ClickType.LeftClick)
        {
            newState = currentState switch
            {
                CellState.Empty => CellState.Ship,
                CellState.Ship => CellState.Water,
                CellState.Water => CellState.Empty,
                _ => CellState.Empty
            };
        }
        else if (clickType == ClickType.RightClick)
        {
            newState = (currentState == CellState.Water) ? CellState.Empty : CellState.Water;
        }

        model.SetCellState(x, y, newState);
    }

    private void OnModelCellStateChanged(int x, int y, CellState state)
    {
        gridView.UpdateCell(x, y, state);
        UpdateRowClueColor(y);
        UpdateColClueColor(x);
    }

    private void UpdateRowClueColor(int y)
    {
        int currentCount = model.GetCurrentRowShipCount(y);
        bool countMatches = (currentCount == model.RowCounts[y]);
        bool isFullyFilled = !model.HasEmptyCellsInRow(y);

        gridView.UpdateRowClue(y, countMatches && isFullyFilled);
    }

    private void UpdateColClueColor(int x)
    {
        int currentCount = model.GetCurrentColShipCount(x);
        bool countMatches = (currentCount == model.ColCounts[x]);
        bool isFullyFilled = !model.HasEmptyCellsInCol(x);

        gridView.UpdateColClue(x, countMatches && isFullyFilled);
    }

    private void OnGameWon()
    {
        Debug.Log("【通关】恭喜你完成了这道谜题！全部规则校验通过！");
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnCellStateChanged -= OnModelCellStateChanged;
            model.OnGameWon -= OnGameWon;
        }
    }
}