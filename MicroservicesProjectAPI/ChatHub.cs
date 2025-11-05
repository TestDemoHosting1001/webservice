using Microsoft.AspNetCore.SignalR;

namespace MicroservicesProjectAPI
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string sender, string message)
        {
            // Broadcast message to all connected clients
            await Clients.All.SendAsync("ReceiveMessage", sender, message, DateTime.UtcNow);
        }
    }
}
