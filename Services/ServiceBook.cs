using BookstoreManager.Entities;

namespace BookstoreManager.Services;
public class ServiceBook : IServiceBook
{
    private readonly List<Book> _books = new List<Book>();
    private static readonly object _lock = new object();

    public bool AddBook(Book Book)
    {
        lock (_lock)
        {
            var result = HasBookForTitleAndAuthor(Book.Title, Book.Author);

            if (result.hasBook)
            {
                return false;
            }

            _books.Add(Book);
            return true;
        }
    }

    public List<Book> GetAllBooks()
    {
        lock (_lock) return _books.ToList();
    }

    public Book? GetBookById(Guid Id)
    {
        lock (_lock) return _books.FirstOrDefault(b => b.Id == Id);
    }

    public bool UpdateBook(Book Book)
    {
        lock (_lock)
        {
            var index = _books.FindIndex(b => b.Id == Book.Id);

            if (index < 0) return false;

            var result = HasBookForTitleAndAuthor(Book.Title, Book.Author);

            if (!result.hasBook || (result.hasBook && result.book.Id == Book.Id))
            {
                _books[index] = Book;
                return true;
            }

            return false;
        }
    }

    public bool DeleteBook(Guid Id)
    {
        lock (_lock) 
        {
            var removed = _books.RemoveAll(b => b.Id == Id);
            return removed > 0;
        }
    }

    private (bool hasBook, Book book) HasBookForTitleAndAuthor(string Title, string Author)
    {
        lock (_lock)
        {
            var book = _books.Find(book => book.Title.Equals(Title) && book.Author.Equals(Author));
            bool hasBook = book != null;
            return (hasBook, book);
        }
    }
}
