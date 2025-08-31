namespace DomainModels.DTOs.MessageEdit
{
    public class CreateMessageEditDto
    {
        public int MessageId { get; set; }
        public string NewContent { get; set; } = string.Empty;
    }
}