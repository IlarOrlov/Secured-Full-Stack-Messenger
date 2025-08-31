using DomainModels;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class WixardDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<UserChat> UserChats { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageEdit> MessageEdits { get; set; }
        public DbSet<MessageReaction> MessageReactions { get; set; }
        public DbSet<MessageAttachment> MessageAttachments { get; set; }

        public WixardDbContext(DbContextOptions<WixardDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(WixardDbContext).Assembly);

            // Composite primary key for MessageReaction
            modelBuilder.Entity<MessageReaction>()
                .HasKey(mr => new { mr.MessageId, mr.UserId });

            modelBuilder.Entity<MessageReaction>()
                .HasOne(mr => mr.Message)
                .WithMany(m => m.Reactions)
                .HasForeignKey(mr => mr.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MessageReaction>()
                .HasOne(mr => mr.User)
                .WithMany()
                .HasForeignKey(mr => mr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Composite primary key for UserChat
            modelBuilder.Entity<UserChat>()
                .HasKey(uc => new { uc.UserId, uc.ChatId });

            modelBuilder.Entity<UserChat>()
                .Property(uc => uc.ChatId)
                .HasColumnName("chat_id");

            modelBuilder.Entity<UserChat>()
                .Property(uc => uc.UserId)
                .HasColumnName("user_id");

            modelBuilder.Entity<UserChat>()
                .Property(uc => uc.IsAdmin)
                .HasColumnName("IsAdmin");

            modelBuilder.Entity<UserChat>()
                .Property(uc => uc.LastSeenAt)
                .HasColumnName("LastSeenAt");

            modelBuilder.Entity<UserChat>()
                .Property(uc => uc.IsMuted)
                .HasColumnName("IsMuted");

            modelBuilder.Entity<UserChat>()
                .HasOne(uc => uc.User)
                .WithMany()
                .HasForeignKey(uc => uc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserChat>()
                .HasOne(uc => uc.Chat)
                .WithMany(c => c.Participants)
                .HasForeignKey(uc => uc.ChatId)
                .OnDelete(DeleteBehavior.Cascade);

            // Fix for Contact relationship to User
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contact>()
                .HasOne(c => c.ContactUser)
                .WithMany()
                .HasForeignKey(c => c.ContactId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}