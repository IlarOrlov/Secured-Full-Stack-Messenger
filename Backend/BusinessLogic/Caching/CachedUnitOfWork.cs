using DomainModels;
using DataAccess.UnitOfWork;
using DataAccess.Repositories;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Caching
{
    public class CachedUnitOfWork : IUnitOfWork
    {
        private readonly IUnitOfWork inner;

        public IRepository<User> Users { get; }
        public IRepository<Contact> Contacts { get; }
        public IRepository<Chat> Chats { get; }
        public IRepository<UserChat> UserChats { get; }
        public IRepository<Message> Messages { get; }
        public IRepository<MessageEdit> MessageEdits { get; }
        public IRepository<MessageReaction> MessageReactions { get; }
        public IRepository<MessageAttachment> MessageAttachments { get; }

        public CachedUnitOfWork(IUnitOfWork inner, ICacheService cache)
        {
            this.inner = inner;

            Users = new CachedRepository<User>(inner.Users, cache);
            Contacts = new CachedRepository<Contact>(inner.Contacts, cache);
            Chats = new CachedRepository<Chat>(inner.Chats, cache);
            UserChats = new CachedRepository<UserChat>(inner.UserChats, cache);
            Messages = new CachedRepository<Message>(inner.Messages, cache);
            MessageEdits = new CachedRepository<MessageEdit>(inner.MessageEdits, cache);
            MessageReactions = new CachedRepository<MessageReaction>(inner.MessageReactions, cache);
            MessageAttachments = new CachedRepository<MessageAttachment>(inner.MessageAttachments, cache);
        }

        public Task<int> CompleteAsync() => inner.CompleteAsync();
        public void Dispose() => inner.Dispose();
    }
}