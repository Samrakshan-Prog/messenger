using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace ChatSignalR.Hubs
{
    public class ChatHub : Hub
    {

        private static ConcurrentDictionary<string, string> OnlineUsers = new ConcurrentDictionary<string, string>();

        public async Task RegisterUser(string username)
        {

            OnlineUsers[Context.ConnectionId] = username;

            
            await Clients.All.SendAsync("UpdateUserList", OnlineUsers.Values.Distinct().ToList());
        }

        public async Task SendMessage(int chatId, string message)
        {
            try
            {
                Console.WriteLine("Sending message...");
                await Clients.Group("chat_" + chatId).SendAsync("realtimeMessage", message);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("Failed to send message: " + e.Message);
            }
        }

        public async Task EnterChat(int chatId)
        {
            try
            {
                Console.WriteLine("Entering chat...");
                await Groups.AddToGroupAsync(Context.ConnectionId, "chat_" + chatId);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("Failed to enter chat: " + e.Message);
            }
        }

        public async Task ExitChat(int chatId)
        {
            try
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, "chat_" + chatId);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("Failed to exit chat: " + e.Message);
            }
        }

        
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string removedUser;
            if (OnlineUsers.TryRemove(Context.ConnectionId, out removedUser))
            {

                await Clients.All.SendAsync("UpdateUserList", OnlineUsers.Values.Distinct().ToList());
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
