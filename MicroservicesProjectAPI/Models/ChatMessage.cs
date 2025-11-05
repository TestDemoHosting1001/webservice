namespace MicroservicesProjectAPI.Models
{
    public class ChatMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Sender { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
    public class ChatInput
    {
        public string Text { get; set; } = string.Empty;
    }

    public class ChatPrediction
    {
        public string PredictedIntent { get; set; } = string.Empty;
    }
}
