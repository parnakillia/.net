namespace Library.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string? Annotation { get; set; }
    public int PageCount { get; set; }
    public decimal Price { get; set; }
    public DateOnly PublishedOn { get; set; }
    public DateOnly? ReadOn { get; set; }
    public bool IsRead { get; set; }
    public BookFormat Format { get; set; }
}
