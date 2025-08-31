using DomainModels.DTOs.MessageAttachment;

namespace BusinessLogic.Interfaces
{
    public interface IMessageAttachmentService
    {
        Task<int> UploadAttachmentAsync(UploadMessageAttachmentDto dto);
        Task<MessageAttachmentDto?> GetAttachmentAsync(int attachmentId);
        Task<DownloadMessageAttachmentDto?> DownloadAttachmentAsync(int attachmentId);
        Task<IEnumerable<MessageAttachmentMetadataDto>> GetMessageAttachmentsAsync(int messageId);
    }
}