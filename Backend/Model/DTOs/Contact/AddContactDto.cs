namespace DomainModels.DTOs.Contact
{
    public class AddContactDto
    {
        public int ContactId { get; set; } // the user to be added
        public string? Nickname { get; set; }
    }
}