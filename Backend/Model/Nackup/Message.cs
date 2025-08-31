namespace DomainModels
{
    public class Message : BaseEntity
    {
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string? Content { get; set; }
        public bool IsDelivered { get; set; } = false;
        public bool IsRead { get; set; } = false;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public override string GetEntityInfo() =>
            $"Message from {SenderId} to {ReceiverId} at {SentAt}: {Content}";

        public string Preview => string.IsNullOrEmpty(Content) ? "" : (Content.Length > 10 ? Content[..10] + "..." : Content);
                                
    }
}