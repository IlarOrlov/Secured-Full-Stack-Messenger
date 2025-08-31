namespace DomainModels.DTOs.MessageReaction
{
    public class MessageReactionSummaryDto
    {
        public string Reaction { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}