using DomainModels.DTOs.User;

namespace BusinessLogic.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetUserAsync(int userId);
        Task<IEnumerable<UserListDto>> GetAllUsersAsync();
        Task<UserProfileDto?> GetUserProfileAsync(int userId);
        Task UpdateUserAsync(int userId, UpdateUserDto dto);
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<AuthenticatedUserDto> RegisterUserAsync(RegisterUserDto dto);
        Task<AuthenticatedUserDto> LoginUserAsync(LoginUserDto dto);
    }
}