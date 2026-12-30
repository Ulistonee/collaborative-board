using CollabBoard.Server.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<BoardHub>("/hub");
app.MapFallbackToFile("index.html");

app.Run();
