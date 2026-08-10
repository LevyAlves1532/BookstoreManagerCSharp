using BookstoreManager.Enums;

namespace BookstoreManager.Communication.Requests;

public class RequestBookJson
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public EnumGenres Genres { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
