namespace DomainModels
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public HashSet<Contact> Contacts { get; set; } = new();
        public List<Chat> Chats { get; set; } = new();
        public UserStatus Status { get; set; } = UserStatus.Offline;

        public event EventHandler<ContactUpdatedEventArgs>? ContactAdded;

        public void AddContact(Contact contact)
        {
            if (!Contacts.Any(c => c.ContactId == contact.ContactId))
            {
                Contacts.Add(contact);
                ContactAdded?.Invoke(this, new ContactUpdatedEventArgs(contact));
            }
        }

        public Chat StartChatWith(User otherUser)
        {
            var chat = Chats.FirstOrDefault(c => c.UserId1 == otherUser.Id || c.UserId2 == otherUser.Id);

            if (chat == null)
            {
                chat = new Chat { UserId1 = this.Id, UserId2 = otherUser.Id };
                Chats.Add(chat);
                otherUser.Chats.Add(chat);
            }
            return chat;
        }

        public void SendMessageTo(User receiver, string content)
        {
            var chat = StartChatWith(receiver);

            var message = new Message
            {
                SenderId = this.Id,
                ReceiverId = receiver.Id,
                Content = content,
                IsDelivered = true,
            };

            chat.SendMessage(message);
        }

        public override string GetEntityInfo() => $"User: {Name}, Email: {Email}";
    }

    public class ContactUpdatedEventArgs : EventArgs
    {
        public Contact Contact { get; }

        public ContactUpdatedEventArgs(Contact contact)
        {
            Contact = contact;
        }
    }

    public enum UserStatus
    {
        Online,
        Offline,
        DoNotDisturb,
        Invisible,
        Away
    }
}