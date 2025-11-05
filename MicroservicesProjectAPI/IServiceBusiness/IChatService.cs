using MicroservicesProjectAPI.Models;

namespace MicroservicesProjectAPI.IServiceBusiness
{
    public interface IChatService
    {
        IEnumerable<ChatMessage> GetMessages();
        ChatMessage AddMessage(ChatMessage message);
    }
}
