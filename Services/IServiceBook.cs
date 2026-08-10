using BookstoreManager.Entities;

namespace BookstoreManager.Services;

public interface IServiceBook
{
    List<Book> GetAllBooks();
    Book? GetBookById(Guid id);
    bool AddBook(Book book);
    bool UpdateBook(Book book);
    bool DeleteBook(Guid id);
}
