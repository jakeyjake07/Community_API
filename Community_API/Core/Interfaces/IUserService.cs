using Community_API.DTOs.User;

namespace Community_API.Core.Interfaces
{
    public interface IUserService
    {
        Task<LoginResponseDto?> Register(RegisterDto registerDto);
        Task<LoginResponseDto?> Login(LoginDto loginDto);
        Task<UserResponseDto?> GetUserById(int id);
        Task<UserResponseDto?> UpdateUser(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUser(int id);
    }
}
