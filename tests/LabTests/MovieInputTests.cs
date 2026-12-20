using MoviesApi.Models;
using Xunit;

public class MovieInputTests
{
    [Fact]
    public void ApplyTrimsTextAndPreservesIdentity()
    {
        var movie = new Movie { Id = 42 };
        new MovieInput("  Мандрівка  ", " Документальний ", 2020, 8.25m).ApplyTo(movie);
        Assert.Equal((42, "Мандрівка", "Документальний", 2020, 8.25m),
            (movie.Id, movie.Title, movie.Genre, movie.Year, movie.Rating));
    }

    [Theory]
    [InlineData("", "Комедія", 2020, 8)]
    [InlineData("Мандрівка", " ", 2020, 8)]
    [InlineData("Мандрівка", "Комедія", 1700, 8)]
    [InlineData("Мандрівка", "Комедія", 2020, 11)]
    public void RejectsInvalidInputMetadata(string title, string genre, int year, int rating)
    {
        // Positional record validation uses attributes on constructor parameters in MVC.
        var inputs = new object[] { title, genre, year, (decimal)rating };
        var parameters = typeof(MovieInput).GetConstructors().Single().GetParameters();
        Assert.Contains(parameters.SelectMany((parameter, i) =>
            parameter.GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.ValidationAttribute), false)
                .Cast<System.ComponentModel.DataAnnotations.ValidationAttribute>()
                .Select(a => a.IsValid(inputs[i]))), valid => !valid);
    }
}
