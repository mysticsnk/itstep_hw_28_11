using itstep_hw_28_11.Library.Members;
using itstep_hw_28_11.Library.Books;
using System.Collections.Generic;

public static class LibraryMembers
{
    public static List<Member> Members = new ()
    {
        new Member
        {
            Name = "Alice Johnson",
            Age = 25,
            Books = new List<Book>()
        },
        new Member
        {
            Name = "Bob Smith",
            Age = 30,
            Books = new List<Book>()
        },
        new Member
        {
            Name = "Clara Williams",
            Age = 22,
            Books = new List<Book>()
        },
        new Member
        {
            Name = "David Brown",
            Age = 28,
            Books = new List<Book>()
        },
        new Member
        {
            Name = "Eva Green",
            Age = 35,
            Books = new List<Book>()
        }
    };
}