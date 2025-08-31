namespace DomainModels
{
    public class Message : Entity
    {
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public bool IsDelivered { get; set; }
        public bool IsRead { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public int? ReceiverId { get; set; }
        public string? Content { get; set; }
        public bool IsDeleted { get; set; }

        public User? Sender { get; set; }
        public Chat? Chat { get; set; }
        public ICollection<MessageAttachment> Attachments { get; set; } = new List<MessageAttachment>();
        public ICollection<MessageEdit> Edits { get; set; } = new List<MessageEdit>();
        public ICollection<MessageReaction> Reactions { get; set; } = new List<MessageReaction>();

        public Message() { }

        public Message(User sender, Chat chat, string content)
        {
            SenderId = sender.Id;
            ChatId = chat.Id;
            Content = content;
        }
    }
}