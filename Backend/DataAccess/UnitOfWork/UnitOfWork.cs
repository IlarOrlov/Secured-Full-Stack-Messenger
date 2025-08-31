using DomainModels;
using DataAccess.Repositories;

namespace DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WixardDbContext context;

        public IRepository<User> Users { get; }
        public IRepository<Contact> Contacts { get; }
        public IRepository<Chat> Chats { get; }
        public IRepository<UserChat> UserChats { get; }
        public IRepository<Message> Messages { get; }
        public IRepository<MessageEdit> MessageEdits { get; }
        public IRepository<MessageReaction> MessageReactions { get; }
        public IRepository<MessageAttachment> MessageAttachments { get; }

        public UnitOfWork(WixardDbContext context)
        {
            this.context = context;
            Users = new Repository<User>(context);
            Contacts = new Repository<Contact>(context);
            Chats = new Repository<Chat>(context);
            UserChats = new Repository<UserChat>(context);
            Messages = new Repository<Message>(context);
            MessageEdits = new Repository<MessageEdit>(context);
            MessageReactions = new Repository<MessageReaction>(context);
            MessageAttachments = new Repository<MessageAttachment>(context);
        }

        public async Task<int> CompleteAsync() => await context.SaveChangesAsync();

        public void Dispose() => context.Dispose();
    }
}