using Community_API.Core.Interfaces;
using Community_API.Data.Entities;
using Community_API.Data.Interfaces;
using Community_API.DTOs.User;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Community_API.Core.Services
{
    public class UserService : IUserService
    {

        private readonly IUserRepo _userRepo;
        private readonly IPasswordService _passwordService;
        private readonly IConfiguration _configuration;


        public UserService(IUserRepo userRepo, IPasswordService passwordService, IConfiguration configuration)
        {
            _userRepo = userRepo;
            _passwordService = passwordService;
            _configuration = configuration;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));

            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiresInMinutes"])),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }

        public async Task<LoginResponseDto?> Register(RegisterDto registerDto)
        {
            if (await _userRepo.UsernameExists(registerDto.Username))
            {
                return null;
            }

            if (await _userRepo.EmailExists(registerDto.Email))
            {
                return null;
            }


            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = _passwordService.HashPassword(registerDto.Password)
            };


            var createdUser = await _userRepo.Create(user);
            var token = GenerateJwtToken(createdUser);

            return new LoginResponseDto
            {
                UserId = createdUser.Id,
                Username = createdUser.Username,
                Email = createdUser.Email,
                Token = token
            };
        }

        public async Task<LoginResponseDto?> Login(LoginDto loginDto)
        {
            var user = await _userRepo.GetUserByUsername(loginDto.Username);

            if (user == null)
            {
                return null;
            }

            if (!_passwordService.VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                return null;
            }

            var token = GenerateJwtToken(user);
            return new LoginResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Token = token
            };
        }

        public async Task<UserResponseDto?> GetUserById(int id)
        {
            var user = await _userRepo.GetUserById(id);
            if (user == null)
            {
                return null;
            }

            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            };
        }


        public async Task<UserResponseDto?> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            var user = await _userRepo.GetUserById(id);
            if (user == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(updateUserDto.Username))
            {
                if (await _userRepo.UsernameExists(updateUserDto.Username))
                {
                    return null;
                }

                user.Username = updateUserDto.Username;
            }

            if (!string.IsNullOrWhiteSpace(updateUserDto.Email))
            {
                if (await _userRepo.EmailExists(updateUserDto.Email))
                {
                    return null;
                }

                user.Email = updateUserDto.Email;
            }

            if (!string.IsNullOrWhiteSpace(updateUserDto.Password))
            {
                user.PasswordHash = _passwordService.HashPassword(updateUserDto.Password);
            }

            var updatedUser = await _userRepo.Update(user);

            return new UserResponseDto
            {
                Id = updatedUser.Id,
                Username = updatedUser.Username,
                Email = updatedUser.Email
            };
        }
        public async Task<bool> DeleteUser(int id)
        {
            return await _userRepo.Delete(id);
        }
    }
}
