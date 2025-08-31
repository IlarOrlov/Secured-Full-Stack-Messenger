namespace DomainModels.DTOs.Contact
{
    public class ContactListDto
    {
        public int ContactId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public string? Nickname { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}