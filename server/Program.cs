using CollabBoard.Server.Data;
using CollabBoard.Server.Hubs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<BoardHub>("/hub");

app.MapGet("/api/health", async (AppDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok(new { db = "ok" })
        : Results.Problem("database unavailable"));

app.MapFallbackToFile("index.html");

app.Run();
