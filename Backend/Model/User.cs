namespace DomainModels
{
    public class User : Entity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int Status { get; set; } = 1;

        public event Action<Message>? OnMessageSent;

        public void SendMessage(Chat chat, string content)
        {
            var message = new Message(this, chat, content);
            OnMessageSent?.Invoke(message);
        }
    }
}