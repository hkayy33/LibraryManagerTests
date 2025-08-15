using Microsoft.VisualStudio.TestPlatform.TestHost;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using NUnit.Framework;

public class Tests
{

    private Book book;
    private Patron p;
    private Library l;

    [SetUp]
    public void setup()
    {
        book = new("Hello", "you");
        p = new("Name");
        l = new();

    }

    [Test]
    public void Check_book_is_initially_available()
    {
        Assert.That(book.IsAvailable, Is.EqualTo(true));
    }

    [Test]
    public void Check_bookBorrowReturnsAnInstanceOfBook()
    {
        Assert.That(book.Borrow, Is.InstanceOf<Book>());
    }

    [Test]
    public void Check_when_borrow_a_book_availability_will_change()
    {
        book.Borrow();
        Assert.That(book.IsAvailable, Is.EqualTo(false));
    }

    [Test]
    public void Check_when_return_book_availability_will_change_to_true()
    {
        book.IsAvailable = false;
        Assert.That(book.ReturnBook, Is.EqualTo(true));
    }

    //Patron class
    [Test]
    public void CheckThatPatronBorrowAddsBookToList()
    {
        book.IsAvailable = true;
        p.Borrow(book);
        Assert.That(p.BorrowedBooks.Count, Is.EqualTo(1));
    }
    [Test]
    public void CheckThatPatronReturnBookRemovesBookFromList()
    {
        book.IsAvailable = false;
        p.ReturnBook(book);
        Assert.That(p.BorrowedBooks.Count, Is.EqualTo(0));
    }

    //Library Class
    [Test]
    public void AddPatronTest()
    {
        l.AddPatron(p);
        Assert.That(l.patrons.Count, Is.EqualTo(1));
    }

    [Test]
    public void RemovePatronTest()
    {
        l.patrons = [p];
        l.RemovePatron(p);
        Assert.That(l.patrons.Count, Is.EqualTo(0));
    }

    [Test]
    public void AddBookTest()
    {
        l.AddBook(book);
        Assert.That(l.Books.Count, Is.EqualTo(1));
    }

    [Test]
    public void RemoveBookTest()
    {
        l.Books = [book];
        l.RemoveBook(book);
        Assert.That(l.Books.Count, Is.EqualTo(0));
    }

    [Test]
    public void GetBookByAuthorTest()
    {
        l.Books = [book];
        l.GetBookByAuthor("you");

        Assert.That(l.Books[0].Author, Is.EqualTo("you"));
    }

    [Test]
    public void GetBookByTitle()
    {
        l.Books = [book];
        l.GetBookByAuthor("Hello");

        Assert.That(l.Books[0].Title, Is.EqualTo("Hello"));
    }

    [Test]
    public void GetAllBooks()
    {
        l.Books = [book, book, book];
        l.GetAllBooks();
        Assert.That(l.Books.Count, Is.EqualTo(3));
    }

    [Test]
    public void CheckIfPatronsCanBorrowBook()
    {
        l.AddBook(book);

        l.AddPatron(p);

        Assert.That(book.IsAvailable, Is.True);

        l.BorrowBook(p, book);

        Assert.That(book.IsAvailable, Is.False);
        Assert.That(p.BorrowedBooks.Contains(book), Is.True);
        Assert.That(l.Books.Contains(book), Is.True);
    }

    [Test]
public void CheckIfPatronsCanReturnBook()
{
    l.AddBook(book);
    l.AddPatron(p);
    l.BorrowBook(p, book);
    
    Assert.That(book.IsAvailable, Is.False);
    Assert.That(p.BorrowedBooks.Contains(book), Is.True);
    
    l.ReturnBook(p, book);
    
    Assert.That(book.IsAvailable, Is.True);
    Assert.That(p.BorrowedBooks.Contains(book), Is.False);
    Assert.That(l.Books.Contains(book), Is.True);
}


}