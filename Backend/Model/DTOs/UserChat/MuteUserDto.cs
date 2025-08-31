namespace DomainModels.DTOs.UserChat
{
    public class MuteUserDto
    {
        public int ChatId { get; set; }
        public int UserId { get; set; }
        public bool IsMuted { get; set; }
    }
}