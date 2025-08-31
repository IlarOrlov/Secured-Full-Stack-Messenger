namespace DomainModels
{
    public class MessageReaction
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public string Reaction { get; set; } = string.Empty;
        public DateTime ReactedAt { get; set; } = DateTime.UtcNow;

        public Message? Message { get; set; }
        public User? User { get; set; }
    }
}