namespace DomainModels.DTOs.MessageAttachment
{
    public class DownloadMessageAttachmentDto
    {
        public string FileName { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
        public byte[] FileData { get; set; } = Array.Empty<byte>();
    }
}