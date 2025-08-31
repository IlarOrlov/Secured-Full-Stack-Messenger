using DomainModels.DTOs.MessageEdit;

namespace BusinessLogic.Interfaces
{
    public interface IMessageEditService
    {
        Task<int> CreateEditAsync(CreateMessageEditDto dto);
        Task<IEnumerable<MessageEditDto>> GetMessageEditsAsync(int messageId);
    }
}