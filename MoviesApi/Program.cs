using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MoviesApi.Data;
var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Lab") ??
    throw new InvalidOperationException("Задайте ConnectionStrings__Lab для Microsoft SQL Server.");
builder.Services.AddDbContext<MovieContext>(o => o.UseSqlServer(connection));
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen(o => o.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Кінотека · REST API",
    Version = "v1",
    Description = "Навчальний каталог фільмів: ASP.NET Core MVC, EF Core та Microsoft SQL Server."
}));
var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o => o.DocumentTitle = "Кінотека · Swagger");
}
app.MapControllers();
app.MapGet("/", () => Results.Redirect(app.Environment.IsDevelopment() ? "/swagger" : "/api/movies")).ExcludeFromDescription();
if (args.Contains("--migrate"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<MovieContext>().Database.MigrateAsync();
    return;
}
await app.RunAsync();
