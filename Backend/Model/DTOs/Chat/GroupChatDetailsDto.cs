namespace DomainModels.DTOs.Chat
{
    public class GroupChatDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte[]? GroupPicture { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ChatParticipantDto> Participants { get; set; } = new();
    }
}