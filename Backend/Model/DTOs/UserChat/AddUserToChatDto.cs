namespace DomainModels.DTOs.UserChat
{
    public class AddUserToChatDto
    {
        public int ChatId { get; set; }
        public int UserId { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}