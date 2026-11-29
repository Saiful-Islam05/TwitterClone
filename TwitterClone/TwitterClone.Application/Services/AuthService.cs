using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using System.Security.Cryptography;

namespace TwitterClone.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public AuthResponseDto? Login(LoginDto loginDto)
        {
            var user = _userRepository.GetUserByEmail(loginDto.Email);

            if (user is null)
                return null;

            var userDto = user.ToDto();

            var userAuthorized = _passwordHasher.VerifyPassword(userDto, loginDto.Password, user.PasswordHash);

            if (!userAuthorized)
                return null;

            var (token, expiryTime) = _tokenService.GetToken(userDto);

            return new AuthResponseDto
            {
                AccessToken = token,
                ExpiryAt = expiryTime,
                UserDto = userDto
            };
        }


        public bool ChangePassword(Guid userId, ChangePasswordDto changePasswordDto)
        {
            var user = _userRepository.GetUserById(userId);

            if (user is null ||
                !_passwordHasher.VerifyPassword(user.ToDto(), changePasswordDto.CurrentPassword, user.PasswordHash))
            {
                return false;
            }

            user.PasswordHash = _passwordHasher.Hash(user.ToDto(), changePasswordDto.NewPassword);
            user.MarkAsModified();
            _userRepository.UpdateUser(user);

            return true;
        }


        
        public string? ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            var user = _userRepository.GetUserByEmail(forgotPasswordDto.Email);

            if (user is null)
                return null;

            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToBase64String(tokenBytes)
                .Replace('+', '-').Replace('/', '_').TrimEnd('=');

           
            user.PasswordResetTokenHash = HashToken(token);
            user.PasswordResetExpiry = DateTime.UtcNow.AddMinutes(30);
            user.MarkAsModified();
            _userRepository.UpdateUser(user);

            return token;
        }

        public bool ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            var user = _userRepository.GetUserByEmail(resetPasswordDto.Email);

            if (user is null ||
                user.PasswordResetTokenHash is null ||
                user.PasswordResetExpiry is null ||
                user.PasswordResetExpiry < DateTime.UtcNow)
            {
                return false;
            }

            var givenHash = HashToken(resetPasswordDto.Token);
            var tokenMatches = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(givenHash),
                Encoding.UTF8.GetBytes(user.PasswordResetTokenHash));

            if (!tokenMatches)
                return false;

            user.PasswordHash = _passwordHasher.Hash(user.ToDto(), resetPasswordDto.NewPassword);

            user.PasswordResetTokenHash = null;
            user.PasswordResetExpiry = null;
            user.MarkAsModified();
            _userRepository.UpdateUser(user);

            return true;
        }

        private static string HashToken(string token)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }


    }
}
