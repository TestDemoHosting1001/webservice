using MicroservicesProjectAPI.IServiceBusiness;
using MicroservicesProjectAPI.Models;

namespace MicroservicesProjectAPI.ServiceBusiness
{
    public class ChatService : IChatService
    {
       
        private readonly List<ChatMessage> _messages = new();

        public IEnumerable<ChatMessage> GetMessages()
        {
            return _messages.OrderByDescending(m => m.Timestamp);
        }

        public ChatMessage AddMessage(ChatMessage message)
        {
            _messages.Add(message);
            return message;
        }
    }
}
