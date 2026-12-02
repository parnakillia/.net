using Microsoft.EntityFrameworkCore;
using Library.Data;
using Library.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();

builder.Services.AddDbContextFactory<LibraryContext>(o =>
    o.UseSqlite("Data Source=library.db"));
builder.Services.AddQuickGridEntityFrameworkAdapter();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>();
app.Run();
