using DomainModels.DTOs.UserChat;

namespace BusinessLogic.Interfaces
{
    public interface IUserChatService
    {
        Task<UserChatDto?> GetUserChatAsync(int chatId, int userId);
        Task AddUserToChatAsync(AddUserToChatDto dto);
        Task UpdateUserChatAsync(UpdateUserChatDto dto);
        Task MuteUserAsync(MuteUserDto dto);
        Task LeaveChatAsync(LeaveChatDto dto);
        Task ChangeAdminStatusAsync(ChangeAdminStatusDto dto);
    }
}