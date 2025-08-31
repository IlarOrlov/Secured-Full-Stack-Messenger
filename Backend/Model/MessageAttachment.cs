namespace DomainModels
{
    public class MessageAttachment : Entity
    {
        public int MessageId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
        public byte[] FileData { get; set; } = Array.Empty<byte>();

        public Message? Message { get; set; }
    }
}