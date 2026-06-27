using Microsoft.EntityFrameworkCore;
using Webrazorpages.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<MoviesContext>(option =>
    option.UseInMemoryDatabase("MyFirstAppDB"));

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/Errors/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();


app.Run();
