namespace itstep_hw_28_11.Library.Books;

public enum Genres
{
    Fantasy,
    SciFi,
    Adventure,
    Sport
    
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public Genres Genre { get; set; }

    public void Print()
    {
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Genre: {Genre}");
    }
    
    public bool IsTitled(string title)
    {
        return Title == title;
    }
}