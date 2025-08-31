namespace DomainModels.DTOs.Chat
{
    public class CreateChatDto
    {
        public bool IsGroup { get; set; }
        public string? Name { get; set; } // optional for non-group
        public byte[]? GroupPicture { get; set; }
        public List<int> ParticipantIds { get; set; } = new();
    }
}