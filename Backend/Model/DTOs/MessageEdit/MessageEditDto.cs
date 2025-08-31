namespace DomainModels.DTOs.MessageEdit
{
    public class MessageEditDto
    {
        public int Id { get; set; }
        public int MessageId { get; set; }
        public DateTime EditedAt { get; set; }
        public string NewContent { get; set; } = string.Empty;
    }
}