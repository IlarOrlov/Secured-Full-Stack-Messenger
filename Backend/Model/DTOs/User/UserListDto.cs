namespace DomainModels.DTOs.User
{
    public class UserListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public int Status { get; set; }
    }
}