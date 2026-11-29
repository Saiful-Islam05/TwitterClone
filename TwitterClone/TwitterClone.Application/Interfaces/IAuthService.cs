using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IAuthService
    {
        AuthResponseDto? Login(LoginDto loginDto);
        bool ChangePassword(Guid userId, ChangePasswordDto changePasswordDto);
        string? ForgotPassword(ForgotPasswordDto forgotPasswordDto);
        bool ResetPassword(ResetPasswordDto resetPasswordDto);
    }
}
