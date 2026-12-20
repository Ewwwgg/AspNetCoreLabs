using CustomersMvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Lab")
    ?? throw new InvalidOperationException("Укажіть рядок підключення ConnectionStrings__Lab.");
builder.Services.AddDbContext<CustomerContext>(options => options.UseSqlServer(connection));
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();
app.UseExceptionHandler("/Customers/Problem");
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Customers}/{action=Index}/{id:int?}");

await using (var scope = app.Services.CreateAsyncScope())
    await scope.ServiceProvider.GetRequiredService<CustomerContext>().Database.MigrateAsync();

await app.RunAsync();
