using itstep_hw_28_11.TicTacToe;

Random rand = new Random();

Board board = new Board();
board.Init();
board.Draw();

int firstPlayerNum = rand.Next(0, 2);
Players currentPlayer = firstPlayerNum == 0 ? Players.PlayerX : Players.PlayerO;

while ( true )
{
    if (currentPlayer == Players.PlayerX)
    {
        Console.WriteLine("Enter your coords: ");
        Console.WriteLine("X: ");
        int x = int.Parse(Console.ReadLine());
        x--;
        Console.WriteLine("Y: ");
        int y = int.Parse(Console.ReadLine());
        y--;

        if (board.CellIsEmpty(x, y))
        {
            board.Move(x, y, Players.PlayerX);
            Console.WriteLine("You, the human have played a move");
        }
        else
        {
            Console.WriteLine("Invalid move, enter another cord.");
            continue;
        }
    }
    else
    {
        List<int[]> emptyCells = board.GetEmptyCells();
        int chosenCellIndex = rand.Next(0, emptyCells.Count);
        int chosenX = emptyCells[chosenCellIndex][0];
        int chosenY = emptyCells[chosenCellIndex][1];
        board.Move(chosenX, chosenY, Players.PlayerO);
        Console.WriteLine("I, the soulless machine have played a move");
    }
    
    board.Draw();

    Players? winner = board.GameWon();
    if (winner == Players.PlayerX)
    {
        Console.WriteLine("Player X won!");
        Environment.Exit(0);
    } else if (winner == Players.PlayerO)
    {
        Console.WriteLine("Player O won!");
        Environment.Exit(0);
    }
    
    currentPlayer = currentPlayer == Players.PlayerX ? Players.PlayerO : Players.PlayerX;
}