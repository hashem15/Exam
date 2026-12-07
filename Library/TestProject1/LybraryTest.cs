
namespace Library;

[TestClass]
public sealed class LybraryTests
{
    [TestMethod]
    public void Borrow_WithValidAmount_UpdatesAvailableCopies()
    {
        Book book = new Book("De Hobbit", 10);
        book.Borrow(3);
        Assert.AreEqual(7, book.AvailableCopies);
    }
    [TestMethod]
    public void Borrow_WithNegativeAmount_ShouldThrowException()
    {
        Book book = new Book("De Hobbit", 10);
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => book.Borrow(-2));
    }
}