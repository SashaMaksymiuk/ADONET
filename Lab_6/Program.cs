using Microsoft.EntityFrameworkCore;
using Lab_6.Hubs;
using Lab_6.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tickets_signalr.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.EnsureSeeded();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<TicketsHub>("/ticketsHub");

app.Run();