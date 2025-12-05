using itstep_hw_28_11.Library.Books;

namespace itstep_hw_28_11.Library.Members;

public class Member
{
    public string Name  { get; set; }
    public int Age  { get; set; }
    public List<Book> Books { get; set; }

    public void AddBook(Book book)
    {
        Books.Add(book);
    }

    public void RemoveBook(Book book)
    {
        Books.Remove(book);
    }

    public void Print()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine("Current books:");
        if (Books.Count == 0)
        {
            Console.WriteLine("None");
        }
        else
        {
            foreach (var book in Books)
            {
                book.Print();
            }
        }
    }
}