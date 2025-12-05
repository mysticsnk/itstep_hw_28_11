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
        Console.WriteLine("Enter your X's coords: ");
        Console.WriteLine("X: ");
        int x = int.Parse(Console.ReadLine());
        x--;
        Console.WriteLine("Y: ");
        int y = int.Parse(Console.ReadLine());
        y--;

        if (board.CellIsEmpty(x, y))
        {
            board.Move(x, y, Players.PlayerX);
        }
        else
        {
            Console.WriteLine("Invalid move, enter another cord.");
            continue;
        }
    }
    else
    {
        Console.WriteLine("Enter your O's coords: ");
        Console.WriteLine("X: ");
        int x = int.Parse(Console.ReadLine());
        x--;
        Console.WriteLine("Y: ");
        int y = int.Parse(Console.ReadLine());
        y--;

        if (board.CellIsEmpty(x, y))
        {
            board.Move(x, y, Players.PlayerO);
        }
        else
        {
            Console.WriteLine("Invalid move, enter another cord.");
            continue;
        }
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