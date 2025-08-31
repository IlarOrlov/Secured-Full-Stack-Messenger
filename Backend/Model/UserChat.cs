namespace DomainModels
{
    public class UserChat
    {
        public int ChatId { get; set; }
        public int UserId { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime? LastSeenAt { get; set; }
        public bool IsMuted { get; set; }

        public User? User { get; set; }
        public Chat? Chat { get; set; }
    }
}