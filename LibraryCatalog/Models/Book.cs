namespace LibraryCatalog.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
    public int AuthorId { get; set; }
}