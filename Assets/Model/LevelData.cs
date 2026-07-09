using System.Collections.Generic;

public class HintData
{
    public int x;
    public int y;
    public HintType hintType;

    public HintData(int x, int y, HintType type)
    {
        this.x = x;
        this.y = y;
        this.hintType = type;
    }
}

public class LevelData
{
    public int Width;
    public int Height;
    public int[] RowCounts;      // 每行战舰格子的目标数量
    public int[] ColCounts;      // 每列战舰格子的目标数量
    public List<HintData> Hints; // 关卡初始提示
    public Dictionary<int, int> ShipInventory; // 期望的战舰配置，例如：[3格船, 1艘] [2格船, 2艘] [1格船, 3艘]

    public LevelData(int w, int h, int[] rows, int[] cols, List<HintData> hints, Dictionary<int, int> inventory)
    {
        Width = w;
        Height = h;
        RowCounts = rows;
        ColCounts = cols;
        Hints = hints;
        ShipInventory = inventory;
    }
}