namespace DomainModels.DTOs.Chat
{
    public class UpdateGroupChatDto
    {
        public int ChatId { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte[]? GroupPicture { get; set; }
    }
}