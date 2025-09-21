namespace ClassEFConsoleApp1.Models;

public class Books
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Author { get; set; }
    public string? Genre { get; set; }
    public int Year { get; set; }

    public Books(int id, string? name, string? author, string? genre, int year)
    {
        Id = id;
        Name = name;
        Author = author;
        Genre = genre;
        Year = year;
    }
    public Books(string? name, string? author, string? genre, int year)
    {
        this.Name = name;
        this.Author = author;
        this.Genre = genre;
        this.Year = year;
    }
}