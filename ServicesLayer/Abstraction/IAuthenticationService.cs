using Microsoft.AspNetCore.Identity;
using ServicesLayer.Dto.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Abstraction
{
    public interface IAuthenticationService
    {
        Task<RegisterResponse> Register(UserRegister userRegister, string baseUrl);
        Task<UserDto> Login(UserLogin userLogin);
        Task<bool> CheckEmail(string email);
        Task ForgotPassword(ForgotPasswordDto forgotPassword);
        Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto model);
        Task<bool> RemoveUser(string email);
    }
}
