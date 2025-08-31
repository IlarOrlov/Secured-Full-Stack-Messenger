namespace DomainModels.DTOs.UserChat
{
    public class ChangeAdminStatusDto
    {
        public int ChatId { get; set; }
        public int UserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}