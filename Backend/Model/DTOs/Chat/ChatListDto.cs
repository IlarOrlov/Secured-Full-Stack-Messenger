namespace DomainModels.DTOs.Chat
{
    public class ChatListDto
    {
        public int Id { get; set; }
        public bool IsGroup { get; set; }
        public string? Name { get; set; }
        public byte[]? GroupPicture { get; set; }
        public string? LastMessagePreview { get; set; }
        public DateTime? LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
    }
}