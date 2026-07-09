using System;
using System.Collections.Generic;

public class GameModel
{
    public int Width { get; private set; }
    public int Height { get; private set; }

    private CellState[,] grid;
    private bool[,] lockedCells;
    private List<HintData> levelHints;

    public int[] RowCounts { get; private set; }
    public int[] ColCounts { get; private set; }
    private Dictionary<int, int> requiredInventory;

    public event Action<int, int, CellState> OnCellStateChanged;
    public event Action OnGameWon;

    public GameModel(LevelData levelData)
    {
        Width = levelData.Width;
        Height = levelData.Height;
        RowCounts = levelData.RowCounts;
        ColCounts = levelData.ColCounts;
        requiredInventory = levelData.ShipInventory;
        levelHints = levelData.Hints;

        grid = new CellState[Width, Height];
        lockedCells = new bool[Width, Height];

        AutoFillZeroLines();
        ApplyInitialHints();
    }

    private void AutoFillZeroLines()
    {
        for (int y = 0; y < Height; y++)
        {
            if (RowCounts[y] == 0)
            {
                for (int x = 0; x < Width; x++)
                {
                    grid[x, y] = CellState.Water;
                    lockedCells[x, y] = true;
                }
            }
        }

        for (int x = 0; x < Width; x++)
        {
            if (ColCounts[x] == 0)
            {
                for (int y = 0; y < Height; y++)
                {
                    grid[x, y] = CellState.Water;
                    lockedCells[x, y] = true;
                }
            }
        }
    }

    private void ApplyInitialHints()
    {
        if (levelHints == null) return;

        foreach (var hint in levelHints)
        {
            grid[hint.x, hint.y] = (hint.hintType == HintType.Water) ? CellState.Water : CellState.Ship;
            lockedCells[hint.x, hint.y] = true;
        }
    }

    public CellState GetCellState(int x, int y)
    {
        return grid[x, y];
    }

    public bool IsCellLocked(int x, int y)
    {
        return lockedCells[x, y];
    }

    public bool HasEmptyCellsInRow(int y)
    {
        for (int x = 0; x < Width; x++)
        {
            if (grid[x, y] == CellState.Empty) return true;
        }
        return false;
    }

    public bool HasEmptyCellsInCol(int x)
    {
        for (int y = 0; y < Height; y++)
        {
            if (grid[x, y] == CellState.Empty) return true;
        }
        return false;
    }

    public int GetCurrentRowShipCount(int y)
    {
        int count = 0;
        for (int x = 0; x < Width; x++)
        {
            if (grid[x, y] == CellState.Ship) count++;
        }
        return count;
    }

    public int GetCurrentColShipCount(int x)
    {
        int count = 0;
        for (int y = 0; y < Height; y++)
        {
            if (grid[x, y] == CellState.Ship) count++;
        }
        return count;
    }

    public void SetCellState(int x, int y, CellState newState)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        if (lockedCells[x, y]) return;

        if (grid[x, y] != newState)
        {
            grid[x, y] = newState;
            OnCellStateChanged?.Invoke(x, y, newState);

            if (CheckWinCondition())
            {
                OnGameWon?.Invoke();
            }
        }
    }

    private bool CheckWinCondition()
    {
        // 1.                  ֤
        for (int y = 0; y < Height; y++)
        {
            if (GetCurrentRowShipCount(y) != RowCounts[y] || HasEmptyCellsInRow(y)) return false;
        }
        for (int x = 0; x < Width; x++)
        {
            if (GetCurrentColShipCount(x) != ColCounts[x] || HasEmptyCellsInCol(x)) return false;
        }

        // 2.   ֤û   κζԽ  ߽Ӵ 
        if (!VerifyNoDiagonalShips()) return false;

        // 3.   ֤  ʼ  ʾ    ״Լ  
        if (!VerifyClueShapes()) return false;

        // 4.   ֤ս   嵥    
        if (!VerifyShipsAndInventory()) return false;

        return true;
    }

    private bool VerifyNoDiagonalShips()
    {
        int[] dx = { -1, 1, -1, 1 };
        int[] dy = { -1, -1, 1, 1 };

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (grid[x, y] == CellState.Ship)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        int nx = x + dx[i];
                        int ny = y + dy[i];
                        if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                        {
                            if (grid[nx, ny] == CellState.Ship) return false;
                        }
                    }
                }
            }
        }
        return true;
    }

    private bool VerifyClueShapes()
    {
        if (levelHints == null) return true;

        foreach (var hint in levelHints)
        {
            int x = hint.x;
            int y = hint.y;

            bool hasLeft = (x > 0 && grid[x - 1, y] == CellState.Ship);
            bool hasRight = (x < Width - 1 && grid[x + 1, y] == CellState.Ship);
            bool hasTop = (y < Height - 1 && grid[x, y + 1] == CellState.Ship);
            bool hasBottom = (y > 0 && grid[x, y - 1] == CellState.Ship);

            switch (hint.hintType)
            {
                case HintType.Water:
                    if (grid[x, y] != CellState.Water) return false;
                    break;
                case HintType.Submarine:
                    if (hasLeft || hasRight || hasTop || hasBottom) return false;
                    break;
                case HintType.LeftEnd:
                    if (!hasRight || hasLeft || hasTop || hasBottom) return false;
                    break;
                case HintType.RightEnd:
                    if (!hasLeft || hasRight || hasTop || hasBottom) return false;
                    break;
                case HintType.TopEnd:
                    if (!hasBottom || hasTop || hasLeft || hasRight) return false;
                    break;
                case HintType.BottomEnd:
                    if (!hasTop || hasBottom || hasLeft || hasRight) return false;
                    break;
                case HintType.Middle:
                    bool validHorizontal = (hasLeft && hasRight && !hasTop && !hasBottom);
                    bool validVertical = (hasTop && hasBottom && !hasLeft && !hasRight);
                    if (!validHorizontal && !validVertical) return false;
                    break;
                case HintType.AnyShip:
                    if (grid[x, y] != CellState.Ship) return false;
                    break;
            }
        }
        return true;
    }

    private bool VerifyShipsAndInventory()
    {
        bool[,] visited = new bool[Width, Height];
        Dictionary<int, int> actualInventory = new Dictionary<int, int>();

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (grid[x, y] == CellState.Ship && !visited[x, y])
                {
                    List<Coordinate> shipCells = new List<Coordinate>();
                    ExploreShipDFS(x, y, visited, shipCells);

                    if (!IsValidShipShape(shipCells, out int shipLength)) return false;

                    if (actualInventory.ContainsKey(shipLength))
                        actualInventory[shipLength]++;
                    else
                        actualInventory[shipLength] = 1;
                }
            }
        }
        return CompareInventory(actualInventory, requiredInventory);
    }

    private void ExploreShipDFS(int x, int y, bool[,] visited, List<Coordinate> shipCells)
    {
        visited[x, y] = true;
        shipCells.Add(new Coordinate(x, y));

        int[] dx = { 0, 0, -1, 1 };
        int[] dy = { -1, 1, 0, 0 };

        for (int i = 0; i < 4; i++)
        {
            int nx = x + dx[i];
            int ny = y + dy[i];

            if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
            {
                if (grid[nx, ny] == CellState.Ship && !visited[nx, ny])
                {
                    ExploreShipDFS(nx, ny, visited, shipCells);
                }
            }
        }
    }

    private bool IsValidShipShape(List<Coordinate> cells, out int length)
    {
        length = cells.Count;
        if (length == 1) return true;

        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;

        foreach (var cell in cells)
        {
            if (cell.x < minX) minX = cell.x;
            if (cell.x > maxX) maxX = cell.x;
            if (cell.y < minY) minY = cell.y;
            if (cell.y > maxY) maxY = cell.y;
        }

        int width = maxX - minX + 1;
        int height = maxY - minY + 1;

        if (width > 1 && height > 1) return false;

        int expectedLength = Math.Max(width, height);
        return length == expectedLength;
    }

    private bool CompareInventory(Dictionary<int, int> actual, Dictionary<int, int> required)
    {
        foreach (var req in required)
        {
            int reqLength = req.Key;
            int reqCount = req.Value;
            actual.TryGetValue(reqLength, out int actCount);
            if (actCount != reqCount) return false;
        }
        foreach (var act in actual)
        {
            if (!required.ContainsKey(act.Key) && act.Value > 0) return false;
        }
        return true;
    }

    private struct Coordinate
    {
        public int x;
        public int y;
        public Coordinate(int x, int y) { this.x = x; this.y = y; }
    }
}