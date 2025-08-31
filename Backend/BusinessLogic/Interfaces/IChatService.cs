using DomainModels.DTOs.Chat;

namespace BusinessLogic.Interfaces
{
    public interface IChatService
    {
        Task<int> CreateChatAsync(CreateChatDto dto);
        Task<ChatDto?> GetChatAsync(int chatId);
        Task<GroupChatDetailsDto?> GetGroupChatDetailsAsync(int chatId);
        Task<IEnumerable<ChatListDto>> GetUserChatsAsync(int userId);
        Task UpdateGroupChatAsync(UpdateGroupChatDto dto);
    }
}