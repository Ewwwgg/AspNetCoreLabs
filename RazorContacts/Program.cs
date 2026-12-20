using Microsoft.AspNetCore.Authentication.Cookies;
using RazorContacts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Login";
    options.Cookie.Name = "RazorContacts.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = false;
});
builder.Services.AddAuthorization();
builder.Services.AddRazorPages(options =>
{
    foreach (var page in new[] { "/Contacts", "/Contact", "/Edit", "/Delete", "/Logout" })
        options.Conventions.AuthorizePage(page);
});
builder.Services.AddSingleton<ContactStore>();
var app = builder.Build();
app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
