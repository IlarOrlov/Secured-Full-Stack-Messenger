namespace DomainModels
{
    public class MessageEdit : Entity
    {
        public int MessageId { get; set; }
        public DateTime EditedAt { get; set; } = DateTime.UtcNow;
        public string NewContent { get; set; } = string.Empty;

        public Message? Message { get; set; }
    }
}