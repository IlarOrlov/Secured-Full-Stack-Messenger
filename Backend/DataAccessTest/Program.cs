using DataAccess;
using DomainModels;
using DataAccess.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessTest
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services.AddDbContext<WixardDbContext>(options =>
                options.UseSqlServer("Data Source=localhost;Initial Catalog=WixardDB;Integrated Security=True;Encrypt=False"));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            var serviceProvider = services.BuildServiceProvider();

            using var scope = serviceProvider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            // Create multiple users
            var users = new List<User>
            {
                new() { Name = "Alice", Email = "alice@example.com", PasswordHash = "hash1" },
                new() { Name = "Bob", Email = "bob@example.com", PasswordHash = "hash2" },
                new() { Name = "Charlie", Email = "charlie@example.com", PasswordHash = "hash3" },
                new() { Name = "Diana", Email = "diana@example.com", PasswordHash = "hash4" },
            };

            foreach (var user in users)
                await unitOfWork.Users.AddAsync(user);
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Users created.");

            // Add contacts
            await unitOfWork.Contacts.AddAsync(new Contact { UserId = users[0].Id, ContactId = users[1].Id, Nickname = "Bobby" });
            await unitOfWork.Contacts.AddAsync(new Contact { UserId = users[2].Id, ContactId = users[3].Id, IsBlocked = true });
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Contacts added.");

            // Create group chats
            var group1 = new Chat { IsGroup = true, Name = "Dev Team" };
            var group2 = new Chat { IsGroup = true, Name = "Friends Chat" };
            await unitOfWork.Chats.AddAsync(group1);
            await unitOfWork.Chats.AddAsync(group2);
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Group chats created.");

            // Add users to groups
            var groupMemberships = new[]
            {
                new UserChat { ChatId = group1.Id, UserId = users[0].Id, IsAdmin = true },
                new UserChat { ChatId = group1.Id, UserId = users[1].Id },
                new UserChat { ChatId = group1.Id, UserId = users[2].Id },

                new UserChat { ChatId = group2.Id, UserId = users[1].Id, IsAdmin = true },
                new UserChat { ChatId = group2.Id, UserId = users[2].Id },
                new UserChat { ChatId = group2.Id, UserId = users[3].Id },
            };

            foreach (var membership in groupMemberships)
                await unitOfWork.UserChats.AddAsync(membership);
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Users added to chats.");

            // Send messages
            var messages = new List<Message>();
            for (int i = 0; i < 3; i++)
            {
                var message = new Message
                {
                    ChatId = group1.Id,
                    SenderId = users[i].Id,
                    Content = $"Message {i + 1} from {users[i].Name}",
                    IsDelivered = true
                };
                await unitOfWork.Messages.AddAsync(message);
                messages.Add(message);
            }
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Messages sent.");

            // Edit messages
            foreach (var msg in messages)
            {
                await unitOfWork.MessageEdits.AddAsync(new MessageEdit
                {
                    MessageId = msg.Id,
                    NewContent = msg.Content + " (edited)"
                });
            }
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Messages edited.");

            // React to messages
            foreach (var msg in messages)
            {
                await unitOfWork.MessageReactions.AddAsync(new MessageReaction
                {
                    MessageId = msg.Id,
                    UserId = users.Last().Id,
                    Reaction = "👍"
                });
            }
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Reactions added.");

            // Attach files
            foreach (var msg in messages)
            {
                await unitOfWork.MessageAttachments.AddAsync(new MessageAttachment
                {
                    MessageId = msg.Id,
                    FileName = $"file_{msg.Id}.txt",
                    MimeType = "text/plain",
                    FileData = new byte[] { 0x10, 0x20, 0x30 }
                });
            }
            await unitOfWork.CompleteAsync();
            Console.WriteLine("Attachments added.");

            Console.WriteLine("✅ Full test data setup completed successfully.");
        }
    }
}