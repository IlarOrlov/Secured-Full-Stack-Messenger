using DomainModels.DTOs.MessageAttachment;

namespace DomainModels.DTOs.Message
{
    public class SendMessageDto
    {
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public string? Content { get; set; }
        public List<MessageAttachmentDto>? Attachments { get; set; }
    }
}