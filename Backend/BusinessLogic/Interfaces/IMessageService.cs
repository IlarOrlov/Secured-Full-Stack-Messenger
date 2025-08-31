using DomainModels.DTOs.Message;

namespace BusinessLogic.Interfaces
{
    public interface IMessageService
    {
        Task<int> SendMessageAsync(SendMessageDto dto);
        Task<MessageDto?> GetMessageAsync(int messageId);
        Task<IEnumerable<MessageSummaryDto>> GetChatMessagesAsync(int chatId);
        Task UpdateMessageAsync(UpdateMessageDto dto);
        Task DeleteMessageAsync(DeleteMessageDto dto);
        Task MarkMessageAsReadAsync(MarkAsReadDto dto);
    }
}