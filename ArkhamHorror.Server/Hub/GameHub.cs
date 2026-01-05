using Microsoft.AspNetCore.SignalR;

namespace GameBoard.Server.Hubs
{
    public class GameHub : Hub
    {
        public async Task JoinGame(string gameId)
        {
            // Groups ist eine Property von Hub, kein statisches Objekt
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
        }

        public async Task SendMove(string gameId, object move)
        {
            await Clients.Group(gameId).SendAsync("ReceiveMove", move);
        }
    }
}