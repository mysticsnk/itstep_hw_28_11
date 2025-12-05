namespace itstep_hw_28_11.Library.Books;
// Сам по собі бук - це просто книга, а LibraryBook буде як книга для бібліотеки,
// тобто книга + кількість, я вирішив окремим класом реалізувати
public class LibraryBook
{
    public Book LBook { get; set; }
    public int Count { get; set; }

    public void ChangeCount(int change)
    {
        if (Count + change <= 0)
        {
            Count = 0;
        }
        else
        {
            Count += change;
        }
    }

    public void Print()
    {
        LBook.Print();
        Console.WriteLine($"Count: {Count}");
    }

    public bool IsTitled(string title)
    {
        return LBook.IsTitled(title);
    }
}