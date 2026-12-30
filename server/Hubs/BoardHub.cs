using Microsoft.AspNetCore.SignalR;
namespace CollabBoard.Server.Hubs;

public class BoardHub : Hub
{
    public async Task Send(string text)
    {
        await Clients.All.SendAsync("message", text);
    }
}