namespace DomainModels.DTOs.Chat
{
    public class ChatParticipantDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsMuted { get; set; }
        public DateTime? LastSeenAt { get; set; }
    }
}