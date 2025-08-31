namespace DomainModels
{
    public class Contact : Entity
    {
        public int UserId { get; set; }
        public int ContactId { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Nickname { get; set; }

        public virtual User? User { get; set; }
        public virtual User? ContactUser { get; set; }
    }
}