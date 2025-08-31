namespace DomainModels.DTOs.MessageReaction
{
    public class RemoveMessageReactionDto
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
    }
}