namespace DomainModels.DTOs.Message
{
    public class DeleteMessageDto
    {
        public int MessageId { get; set; }
        public bool IsDeleted { get; set; } = true;
    }
}