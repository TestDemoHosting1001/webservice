using MicroservicesProjectAPI.IServiceBusiness;
using MicroservicesProjectAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.ML;

namespace MicroservicesProjectAPI.Controllers
{
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        private readonly IHubContext<ChatHub> _chatHub;
        private static readonly MLContext _mlContext = new MLContext();
        private static readonly ITransformer _model = _mlContext.Model.Load("chatModel.zip", out _);
        private static readonly PredictionEngine<ChatInput, ChatPrediction> _predEngine =
            _mlContext.Model.CreatePredictionEngine<ChatInput, ChatPrediction>(_model);
        public ChatController(IChatService chatService, IHubContext<ChatHub> chatHub)
        {
            _chatService = chatService;
            _chatHub = chatHub;
        }

        [HttpGet]
        public IActionResult GetMessages()
        {
            var messages = _chatService.GetMessages();
            return Ok(messages);
        }

        // POST: api/chat
        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessage request)
        {
            if (string.IsNullOrWhiteSpace(request.Sender) || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Sender and message are required.");

            // Save the message
            var msg = _chatService.AddMessage(request);

            // Broadcast to all connected SignalR clients
            await _chatHub.Clients.All.SendAsync("ReceiveMessage", msg.Sender, msg.Message, msg.Timestamp);

            return Ok(msg);
        }


            [HttpPost("send")]
            public IActionResult Send([FromBody] ChatInput request)
            {
                var prediction = _predEngine.Predict(request);
                var response = GenerateResponse(prediction.PredictedIntent);
                return Ok(new { intent = prediction.PredictedIntent, response });
            }

            private string GenerateResponse(string intent) =>
                intent switch
                {
                    "Greeting" => "Hello! How can I help you today?",
                    "Goodbye" => "Goodbye! Have a nice day.",
                    "Question" => "I'm ChatBot! I can answer simple questions.",
                    _ => "Sorry, I didn’t understand that."
                };
       
    }
}
