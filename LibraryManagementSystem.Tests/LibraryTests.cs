using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class LibraryTests
{
    [TestMethod]
    public void Test_AddBook()
    {
        var library = new Library();
        var book = new Book("C#", "MS", "123");

        library.AddBook(book);

        Assert.AreEqual(1, library.Books.Count);
    }

    [TestMethod]
    public void Test_RegisterBorrower()
    {
        var library = new Library();
        var borrower = new Borrower("Shadab", "001");

        library.RegisterBorrower(borrower);

        Assert.AreEqual(1, library.Borrowers.Count);
    }

    [TestMethod]
    public void Test_BorrowBook()
    {
        var library = new Library();
        var book = new Book("C#", "MS", "123");
        var borrower = new Borrower("Shadab", "001");

        library.AddBook(book);
        library.RegisterBorrower(borrower);

        library.BorrowBook("123", "001");

        Assert.IsTrue(book.IsBorrowed);
        Assert.AreEqual(1, borrower.BorrowedBooks.Count);
    }

    [TestMethod]
    public void Test_ReturnBook()
    {
        var library = new Library();
        var book = new Book("C#", "MS", "123");
        var borrower = new Borrower("Shadab", "001");

        library.AddBook(book);
        library.RegisterBorrower(borrower);

        library.BorrowBook("123", "001");
        library.ReturnBook("123", "001");

        Assert.IsFalse(book.IsBorrowed);
        Assert.AreEqual(0, borrower.BorrowedBooks.Count);
    }

    [TestMethod]
    public void Test_ViewBooks()
    {
        var library = new Library();
        library.AddBook(new Book("C#", "MS", "123"));

        Assert.AreEqual(1, library.ViewBooks().Count);
    }
}