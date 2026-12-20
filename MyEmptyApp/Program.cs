using System.Diagnostics;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy("LabOrigin", policy => policy.WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST").WithHeaders("Content-Type")));

var app = builder.Build();
app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();
    try { await next(context); }
    finally
    {
        app.Logger.LogInformation("{Method} {Path} → {Status} ({Milliseconds:F1} ms)",
            context.Request.Method, context.Request.Path, context.Response.StatusCode, timer.Elapsed.TotalMilliseconds);
    }
});
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRouting();
app.UseCors("LabOrigin");
app.UseStaticFiles();

app.MapGet("/", () => Results.Text("Hello World!"));

app.MapGet("/about", () => InfoPage("Про застосунок",
    "MyEmptyApp — навчальна лабораторія ASP.NET Core. Тут можна перевірити маршрути, JSON-запити та роботу вебкалькулятора."));
app.MapGet("/contact", () => InfoPage("Контакти",
    "Навчальний проєкт IT STEP. Автор: Єгор Скіденець. Група: PV411. GitHub: Ewwwgg."));
app.MapGet("/calculator", () => Results.Redirect("/calculator.html"));

app.MapPost("/echo", async (HttpRequest request, CancellationToken cancellationToken) =>
{
    if (!request.HasJsonContentType())
        return Results.Problem(statusCode: 415, title: "Надішліть дані у форматі application/json.");

    try
    {
        using var json = await JsonDocument.ParseAsync(request.Body, cancellationToken: cancellationToken);
        return Results.Json(json.RootElement.Clone());
    }
    catch (JsonException)
    {
        return Results.Problem(statusCode: 400, title: "Некоректний JSON.");
    }
});

app.Run();

static IResult InfoPage(string title, string description)
{
    // Обидва параметри задаються в коді, але кодуємо їх для безпечного HTML.
    var safeTitle = System.Net.WebUtility.HtmlEncode(title);
    var safeDescription = System.Net.WebUtility.HtmlEncode(description);
    return Results.Content($"""
        <!doctype html>
        <html lang="uk">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>{safeTitle} | MyEmptyApp</title>
          <link rel="stylesheet" href="/site.css">
        </head>
        <body>
          <header class="topbar"><a class="brand" href="/">MyEmptyApp</a>
            <nav aria-label="Головна навігація"><a href="/about">Про застосунок</a><a href="/contact">Контакти</a><a href="/calculator">Калькулятор</a></nav>
          </header>
          <main class="sheet"><p class="eyebrow">IT STEP • ASP LESSON 01</p><h1>{safeTitle}</h1><p class="intro">{safeDescription}</p></main>
        </body>
        </html>
        """, "text/html; charset=utf-8");
}
