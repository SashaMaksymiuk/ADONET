using Microsoft.EntityFrameworkCore;
using Lab_8.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tickets_ts_api.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.EnsureSeeded();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();