using System.ComponentModel.DataAnnotations;
namespace MoviesApi.Models;

public sealed class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Year { get; set; }
    public decimal Rating { get; set; }
}

public sealed record MovieInput(
    [Required(ErrorMessage = "Вкажіть назву."), StringLength(160)] string Title,
    [Required(ErrorMessage = "Вкажіть жанр."), StringLength(80)] string Genre,
    [Range(1888, 2100)] int Year,
    [Range(typeof(decimal), "0", "10")] decimal Rating)
{
    public void ApplyTo(Movie movie)
    {
        movie.Title = Title.Trim();
        movie.Genre = Genre.Trim();
        movie.Year = Year;
        movie.Rating = Rating;
    }
}
