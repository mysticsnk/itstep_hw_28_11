using itstep_hw_28_11.Library.Members;
using itstep_hw_28_11.Library.Books;

namespace itstep_hw_28_11.Library.Operations;

public static class Operation
{
    public static void GetBook(string title, Member member)
    {
        if (LibraryBooks.CurrentlyHasBook(title))
        {
            LibraryBooks.ChangeCountOfBook(title, -1);
            Book givenBook = LibraryBooks.LibraryInventory.Find(b => b.IsTitled(title)).LBook;
            member.AddBook(givenBook);
        }
        else
        {
            Console.WriteLine("Sorry, we don't have that book.");
        }
    }

    public static void ReturnBook(string title, Member member)
    {
        if (LibraryBooks.HasBook(title))
        {
            LibraryBooks.ChangeCountOfBook(title, 1);
            Book givenBook = LibraryBooks.LibraryInventory.Find(b => b.IsTitled(title)).LBook;
            member.RemoveBook(givenBook);
        }
        else
        {
            Console.WriteLine("Sorry, we don't have that book.");
        }
    }
}