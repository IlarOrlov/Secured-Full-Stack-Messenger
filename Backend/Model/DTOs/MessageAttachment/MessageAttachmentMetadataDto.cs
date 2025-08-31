namespace DomainModels.DTOs.MessageAttachment
{
    public class MessageAttachmentMetadataDto
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
    }
}