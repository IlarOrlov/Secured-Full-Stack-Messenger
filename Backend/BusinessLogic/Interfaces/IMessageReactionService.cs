using DomainModels.DTOs.MessageReaction;

namespace BusinessLogic.Interfaces
{
    public interface IMessageReactionService
    {
        Task AddReactionAsync(CreateMessageReactionDto dto);
        Task RemoveReactionAsync(RemoveMessageReactionDto dto);
        Task<IEnumerable<MessageReactionDto>> GetMessageReactionsAsync(int messageId);
        Task<IEnumerable<MessageReactionSummaryDto>> GetReactionSummaryAsync(int messageId);
    }
}