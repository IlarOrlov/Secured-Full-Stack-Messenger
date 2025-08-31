namespace DomainModels.DTOs.User
{
    public class UpdateUserDto
    {
        public string Name { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public int Status { get; set; }
    }
}