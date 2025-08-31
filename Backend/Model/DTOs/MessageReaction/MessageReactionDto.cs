namespace DomainModels.DTOs.MessageReaction
{
    public class MessageReactionDto
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public string Reaction { get; set; } = string.Empty;
        public DateTime ReactedAt { get; set; }
        public string? UserName { get; set; } // Optional display name
    }
}