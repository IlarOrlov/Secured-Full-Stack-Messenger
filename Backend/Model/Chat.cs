namespace DomainModels
{
    public class Chat : Entity
    {
        public bool IsGroup { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Name { get; set; }
        public byte[]? GroupPicture { get; set; }
        public ICollection<UserChat> Participants { get; set; } = new List<UserChat>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}