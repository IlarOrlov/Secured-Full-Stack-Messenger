namespace DomainModels.DTOs.UserChat
{
    public class UpdateUserChatDto
    {
        public int ChatId { get; set; }
        public int UserId { get; set; }
        public bool? IsAdmin { get; set; }
        public bool? IsMuted { get; set; }
        public DateTime? LastSeenAt { get; set; }
    }
}