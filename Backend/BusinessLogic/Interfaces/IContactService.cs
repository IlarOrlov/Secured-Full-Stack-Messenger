using DomainModels.DTOs.Contact;

namespace BusinessLogic.Interfaces
{
    public interface IContactService
    {
        Task<IEnumerable<ContactListDto>> GetUserContactsAsync(int userId);
        Task<ContactDto?> GetContactAsync(int contactId);
        Task AddContactAsync(int userId, AddContactDto dto);
        Task UpdateContactAsync(UpdateContactDto dto);
        Task BlockContactAsync(int userId, BlockContactDto dto);
        Task DeleteContactAsync(int userId, int contactId);
    }
}