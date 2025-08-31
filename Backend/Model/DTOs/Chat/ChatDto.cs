namespace DomainModels.DTOs.Chat
{
    public class ChatDto
    {
        public int Id { get; set; }
        public bool IsGroup { get; set; }
        public string? Name { get; set; }
        public byte[]? GroupPicture { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}