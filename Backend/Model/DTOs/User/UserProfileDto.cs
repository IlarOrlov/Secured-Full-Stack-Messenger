namespace DomainModels.DTOs.User
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Status { get; set; }
    }
}