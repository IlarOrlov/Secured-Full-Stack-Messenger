using DomainModels.DTOs.MessageEdit;
using DomainModels.DTOs.MessageReaction;
using DomainModels.DTOs.MessageAttachment;

namespace DomainModels.DTOs.Message
{
    public class MessageDto
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string? Content { get; set; }
        public bool IsDelivered { get; set; }
        public bool IsRead { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsDeleted { get; set; }

        public List<MessageAttachmentDto> Attachments { get; set; } = new();
        public List<MessageEditDto> Edits { get; set; } = new();
        public List<MessageReactionDto> Reactions { get; set; } = new();
    }
}