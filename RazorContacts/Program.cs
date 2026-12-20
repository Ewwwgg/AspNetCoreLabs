using RazorContacts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton<ContactStore>();
var app = builder.Build();
app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
