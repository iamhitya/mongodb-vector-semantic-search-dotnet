namespace Movies.Search.Api.Services;

public interface IMovieService
{
    Task<List<Movie>> GetMoviesAsync(string? term = null, int limit = 10);
}
