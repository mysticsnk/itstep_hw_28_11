namespace itstep_hw_28_11.Library.Books;

public static class LibraryBooks
{
    public static List<LibraryBook> LibraryInventory = new ()
    {
        new LibraryBook
        {
            LBook = new Book
            {
                Title = "Harry Potter and the Sorcerer's Stone",
                Author = "J.K. Rowling",
                Genre = Genres.Fantasy
            },
            Count = 1
        },
        // Жирний список для тестів від чатіка
        // new LibraryBook
        // {
        //     LBook = new Book
        //     {
        //         Title = "The Martian",
        //         Author = "Andy Weir",
        //         Genre = Genres.SciFi
        //     },
        //     Count = 3
        // },
        // new LibraryBook
        // {
        //     LBook = new Book
        //     {
        //         Title = "Treasure Island",
        //         Author = "Robert Louis Stevenson",
        //         Genre = Genres.Adventure
        //     },
        //     Count = 4
        // },
        // new LibraryBook
        // {
        //     LBook = new Book
        //     {
        //         Title = "Moneyball",
        //         Author = "Michael Lewis",
        //         Genre = Genres.Sport
        //     },
        //     Count = 2
        // },
        // new LibraryBook
        // {
        //     LBook = new Book
        //     {
        //         Title = "The Hobbit",
        //         Author = "J.R.R. Tolkien",
        //         Genre = Genres.Fantasy
        //     },
        //     Count = 6
        // }
    };

    public static void PrintBooks()
    {
        Console.WriteLine("-- All library books --");
        foreach (var book in LibraryInventory)
            book.Print();
    }

    public static bool HasBook(string title)
    {
        foreach (var book in LibraryInventory)
            if (book.IsTitled(title))
                return true;
        
        return false;
    }
    
    public static bool CurrentlyHasBook(string title)
    {
        foreach (var book in LibraryInventory)
            if (book.IsTitled(title) && book.Count >= 1)
                return true;
        
        return false;
    }

    public static void ChangeCountOfBook(string title, int change)
    {
        for (int i = 0; i < LibraryInventory.Count; i++)
            if (LibraryInventory[i].LBook.Title == title)
                LibraryInventory[i].ChangeCount(change);
    }
    
    
}