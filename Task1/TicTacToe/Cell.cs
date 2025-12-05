namespace itstep_hw_28_11.TicTacToe;

public enum CellState
{
    IsPlayerX,
    IsPlayerO,
    IsEmpty
}

public class Cell
{
    public CellState State { get; set; }

    public void Init()
    {
        State = CellState.IsEmpty;
    }

    public bool IsEmpty()
    {
        return State == CellState.IsEmpty;
    }

    public void Draw()
    {
        string cellSign = State switch
        {
            CellState.IsPlayerX => " X ",
            CellState.IsPlayerO => " O ",
            CellState.IsEmpty => "   "
        };
        
        Console.Write(cellSign);
    }
}