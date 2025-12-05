using itstep_hw_28_11.Library;
using itstep_hw_28_11.Library.Books;
using itstep_hw_28_11.Library.Operations;

LibraryMembers.Members[0].Print();
LibraryBooks.PrintBooks();

Operation.GetBook("Harry Potter and the Sorcerer's Stone", LibraryMembers.Members[0]);
Console.WriteLine("-- After getting book --");
LibraryMembers.Members[0].Print();
LibraryBooks.PrintBooks();

Operation.ReturnBook("Harry Potter and the Sorcerer's Stone", LibraryMembers.Members[0]);
Console.WriteLine("-- After returning book --");
LibraryMembers.Members[0].Print();
LibraryBooks.PrintBooks();