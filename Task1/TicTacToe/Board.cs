namespace itstep_hw_28_11.TicTacToe;

public enum Players
{
    PlayerX,
    PlayerO
}

public class Board
{
    public Cell[,] Cells;
    private int MaxSize = 3;
    int[][] WinCombinations =
    {
        new[] { 0,0, 0,1, 0,2 },
        new[] { 1,0, 1,1, 1,2 },
        new[] { 2,0, 2,1, 2,2 },

        new[] { 0,0, 1,0, 2,0 },
        new[] { 0,1, 1,1, 2,1 },
        new[] { 0,2, 1,2, 2,2 },

        new[] { 0,0, 1,1, 2,2 },
        new[] { 0,2, 1,1, 2,0 }
    };

    public void Init()
    {
        Cells = new Cell[MaxSize, MaxSize];
        for (int i = 0; i < MaxSize; i++)
            for (int j = 0; j < MaxSize; j++)
            {
                Cells[i, j] = new Cell();
                Cells[i, j].Init();
            }
    }

    public void Draw()
    {
        for (int i = 0; i < MaxSize; i++)
        {
            for (int j = 0; j < MaxSize; j++)
                Cells[i, j].Draw();
            Console.WriteLine();
        }
    }

    public bool CellIsEmpty(int x, int y)
    {
        return Cells[x, y].IsEmpty();
    }

    public List<int[]> GetEmptyCells()
    {
        var emptyCells = new List<int[]>();
        for (int i = 0; i < MaxSize; i++)
        {
            for (int j = 0; j < MaxSize; j++) 
            {
                if (Cells[i, j].IsEmpty())
                {
                    emptyCells.Add(new int[] { i, j });
                }
            }
        }
        return emptyCells;
    }

    public void Move(int x, int y,  Players player)
    {
            Cells[x, y].State = player == Players.PlayerX ? CellState.IsPlayerX : CellState.IsPlayerO;
    }
    

    public Players? GameWon()
    {
        foreach (int[] comb in WinCombinations)
        {
            if (Cells[comb[0], comb[1]].State == Cells[comb[2], comb[3]].State &&
                Cells[comb[2], comb[3]].State == Cells[comb[4], comb[5]].State &&
                Cells[comb[0], comb[1]].State != CellState.IsEmpty)
            {
                Players? winner = Cells[comb[0], comb[1]].State switch
                {
                    CellState.IsPlayerX => Players.PlayerX,
                    CellState.IsPlayerO => Players.PlayerO,
                };
                return winner;
            }
            
        }
        return null;
    }
}