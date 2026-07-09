public enum CellState
{
    Empty,      // 空白
    Water,      // 水域
    Ship        // 战舰
}

public enum ClickType
{
    LeftClick,  // 左键循环切换
    RightClick  // 右键直接标记/取消水域
}

public enum HintType
{
    Water,         // 提示是水域
    Submarine,     // 提示是圆点（1格独占潜艇）
    LeftEnd,       // 提示是左圆头（右边必须是战舰，左/上/下不能有战舰）
    RightEnd,      // 提示是右圆头（左边必须是战舰，右/上/下不能有战舰）
    TopEnd,        // 提示是上圆头（下边必须是战舰，上/左/右不能有战舰）
    BottomEnd,     // 提示是下圆头（上边必须是战舰，下/左/右不能有战舰）
    Middle,        // 提示是中段（必须是横向或纵向夹在中间）
    AnyShip        // 提示是通用战舰（只要求是战舰）
}