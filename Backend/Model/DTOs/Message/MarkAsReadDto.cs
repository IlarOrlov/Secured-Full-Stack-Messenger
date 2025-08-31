namespace DomainModels.DTOs.Message
{
    public class MarkAsReadDto
    {
        public int MessageId { get; set; }
        public int UserId { get; set; }
    }
}