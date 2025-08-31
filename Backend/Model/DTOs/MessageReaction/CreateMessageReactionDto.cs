namespace DomainModels.DTOs.MessageReaction
{
    public class CreateMessageReactionDto
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public string Reaction { get; set; } = string.Empty;
    }
}