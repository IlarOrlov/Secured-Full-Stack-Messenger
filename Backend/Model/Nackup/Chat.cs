namespace DomainModels
{
    public class Chat : BaseEntity
    {
        public int UserId1 { get; set; }
        public int UserId2 { get; set; }
        public bool IsGroup { get; set; }
        public List<Message> Messages { get; private set; } = new();

        public event EventHandler<MessageReceivedEventArgs>? MessageReceived;

        public void SendMessage(Message message)
        {
            if (message.SenderId != UserId1 && message.SenderId != UserId2)
                throw new InvalidOperationException("Sender is not part of this chat!");

            message.SentAt = DateTime.UtcNow;
            message.IsDelivered = true;

            Messages.Add(message);
            MessageReceived?.Invoke(this, new MessageReceivedEventArgs(message));
        }

        public List<Message> GetUnreadMessages()
        {
            var unread = Messages.Where(m => !m.IsRead).ToList();
            unread.ForEach(m => m.IsRead = true); // Mark as read
            return unread;
        }

        public override string GetEntityInfo() =>
            $"Chat between User {UserId1} and User {UserId2}, Total Messages: {Messages.Count}";
    }

    public class MessageReceivedEventArgs : EventArgs
    {
        public Message Message { get; }

        public MessageReceivedEventArgs(Message message)
        {
            Message = message;
        }
    }
}