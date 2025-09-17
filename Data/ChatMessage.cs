namespace SKWebChatBot.Data;

public class ChatMessage
    {
        public int Id { get; set; }
        public required string SessionId { get; set; } // Unique per user session
        public required string Message { get; set; }
        public required string Sender { get; set; } // "User" or "Bot"
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }