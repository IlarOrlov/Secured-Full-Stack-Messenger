namespace DomainModels
{
    public class Contact : BaseEntity
    {
        public int UserId { get; set; }
        public int ContactId { get; set; }
        public string? Nickname { get; set; }
        public bool IsBlocked { get; set; } = false;

        public override string GetEntityInfo() =>
            $"Contact between User {UserId} and User {ContactId}, Nickname: {Nickname}, Blocked: {IsBlocked}";
    }
}