using BookstoreManager.Communication.Requests;
using BookstoreManager.Communication.Responses;
using BookstoreManager.Entities;
using BookstoreManager.Enums;
using BookstoreManager.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookController : ControllerBase
{
    private readonly IServiceBook _serviceBook;

    public BookController(IServiceBook serviceBook)
    {
        _serviceBook = serviceBook;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseMinimalBookJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public IActionResult Create([FromBody] RequestBookJson request)
    {
        Book book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            Genres = request.Genres,
            Price = request.Price,
            Stock = request.Stock,
        };

        if (!Enum.IsDefined(typeof(EnumGenres), request.Genres))
        {
            return BadRequest("Genre invalid");
        }

        if (request.Price < 0 || request.Stock < 0)
        {
            return BadRequest("Price or stock invalids");
        }

        if (request.Title.Length < 2 || request.Title.Length > 120)
        {
            return BadRequest("The title must be between 2 and 120 characters long");
        }

        if (request.Author.Length < 2 || request.Author.Length > 120)
        {
            return BadRequest("The author must be between 2 and 120 characters long");
        }

        var created = _serviceBook.AddBook(book);

        if (!created)
        {
            return Conflict("Exists book with title and author");
        }

        return Created(string.Empty, new ResponseMinimalBookJson
        { 
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
        });
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseMinimalBookJson>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var books = _serviceBook.GetAllBooks();

        var listBooks = books.Select(b => new ResponseMinimalBookJson
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Price = b.Price
        }).ToList();

        return Ok(listBooks);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseBookJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid Id)
    {
        var book = _serviceBook.GetBookById(Id);

        if (book == null)
        {
            return NotFound("Book not found");
        }
        
        return Ok(new ResponseBookJson
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genres = book.Genres,
            Price = book.Price,
            Stock = book.Stock,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt,
        });
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public IActionResult Update([FromRoute] Guid Id, [FromBody] RequestBookJson request)
    {
        if (!Enum.IsDefined(typeof(EnumGenres), request.Genres))
        {
            return BadRequest("Genre invalid");
        }

        if (request.Price < 0 || request.Stock < 0)
        {
            return BadRequest("Price or stock invalids");
        }

        if (request.Title.Length < 2 || request.Title.Length > 120)
        {
            return BadRequest("The title must be between 2 and 120 characters long");
        }

        if (request.Author.Length < 2 || request.Author.Length > 120)
        {
            return BadRequest("The author must be between 2 and 120 characters long");
        }

        var book = _serviceBook.GetBookById(Id);

        if (book == null)
        {
            return NotFound("Book not found");
        }

        book.Title = request.Title;
        book.Author = request.Author;
        book.Price = request.Price;
        book.Stock = request.Stock;
        book.UpdatedAt = DateTime.Now;

        var updated = _serviceBook.UpdateBook(book);

        if (!updated)
        {
            return Conflict("Exists book with title and author");
        }

        return NoContent();
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult Deleted([FromRoute] Guid Id)
    {
        var book = _serviceBook.GetBookById(Id);

        if (book == null)
        {
            return NotFound("Book not found");
        }

        _serviceBook.DeleteBook(Id);

        return NoContent();
    }
}
