namespace DomainModels.DTOs.Message
{
    public class UpdateMessageDto
    {
        public int MessageId { get; set; }
        public string NewContent { get; set; } = string.Empty;
    }
}