namespace DomainModels.DTOs.MessageEdit
{
    public class MessageEditSummaryDto
    {
        public DateTime EditedAt { get; set; }
        public string NewContent { get; set; } = string.Empty;
    }
}