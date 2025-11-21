using Microsoft.Extensions.AI;
using MongoDB.Driver;
using Movies.Search.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(builder.Configuration.GetConnectionString("MongoDb")));
builder.Services.AddSingleton<IMovieService, MovieService>();

builder.Services.AddEmbeddingGenerator(
    new OllamaEmbeddingGenerator(builder.Configuration["Ollama:Url"]!, "mxbai-embed-large"));

//builder.Services.AddHostedService<MovieEmbeddingsGenerator>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());

app.MapGet("/api/movies", async (IMovieService movieService, string? term = null, int limit = 10) =>
{
    var movies = await movieService.GetMoviesAsync(term, limit);

    return Results.Ok(movies);
});

app.Run();
