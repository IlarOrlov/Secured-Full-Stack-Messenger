using DomainModels;
using DataAccess.Repositories;

namespace DataAccess.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Contact> Contacts { get; }
        IRepository<Chat> Chats { get; }
        IRepository<UserChat> UserChats { get; }
        IRepository<Message> Messages { get; }
        IRepository<MessageEdit> MessageEdits { get; }
        IRepository<MessageReaction> MessageReactions { get; }
        IRepository<MessageAttachment> MessageAttachments { get; }
        Task<int> CompleteAsync();
    }
}