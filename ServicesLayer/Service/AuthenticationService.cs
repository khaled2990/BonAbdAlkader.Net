using DomainLayer.Entity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServicesLayer.Abstraction;
using ServicesLayer.Dto.Users;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;

using System.Net;
using System.Security.Claims;
using System.Text;


namespace ServicesLayer.Service
{
    internal class AuthenticationService: IAuthenticationService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailConfirm _emailConfirm;
        private readonly IWebHostEnvironment _webHostEnvironment;
                
        public AuthenticationService(UserManager<User> userManager ,
                                     RoleManager<IdentityRole> roleManager ,
                                     IConfiguration configuration,
                                     IEmailConfirm emailConfirm ,
                                     IWebHostEnvironment webHostEnvironment
                                    
                                    )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _emailConfirm = emailConfirm;
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<bool> CheckEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user is not null;
        }
        public async Task<UserDto> Login(UserLogin userLogin)
        {
            var user=await _userManager.FindByEmailAsync(userLogin.Email);
            if(user is null) throw new Exception("Invalid email or password");
            if (!user.EmailConfirmed) throw new Exception("Email Is Not Confirmed");
            var checkPass=await _userManager.CheckPasswordAsync(user, userLogin.Password);
            if(!checkPass) throw new Exception("Invalid email or password");
            var role=await _userManager.GetRolesAsync(user);
            return new UserDto
            {
                token = await CreateToken(user),
                id = user.Id,
                name = user.DisPlayName,
                role = role.FirstOrDefault()
            };
        }

        public async Task<RegisterResponse> Register(UserRegister userRegister, string baseUrl)
        {
            var getUser=await _userManager.FindByEmailAsync(userRegister.Email);
            if(getUser is not null)
            {
                if(getUser.EmailConfirmed == false)
                {
                   await _userManager.DeleteAsync(getUser);
                }
            }
            var user = new User()
            {
                Email = userRegister.Email,
                UserName=userRegister.Email,
                DisPlayName=userRegister.DisPlayName ,
                PhoneNumber=userRegister.PhoneNumber,
                EmailConfirmed=false

            };
            var result=await _userManager.CreateAsync(user,userRegister.Password);
            if (!result.Succeeded)
            {
                var error = string.Join(", ",
                    result.Errors.Select(e => e.Description));
                throw new Exception(error);
            }
            await _userManager.AddToRoleAsync(user, "user");
            var token=await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken=WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link = $"{baseUrl}/api/Authentication/confirmEmail?userId={user.Id}&token={encodedToken}";
            await _emailConfirm.SendEmail(user.Email, "Confirm Email", body(link));
            return new RegisterResponse
            {
                Message = "Registration successful. Please check your email to confirm your account."
            };
        }

        public async Task ForgotPassword(ForgotPasswordDto forgotPassword)
        {
            var user = await _userManager.FindByEmailAsync(forgotPassword.Email);

            if (user is null) return;

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = WebUtility.UrlEncode(token);
            var encodedEmail = WebUtility.UrlEncode(user.Email);

            var baseUrl = _configuration["Urls:BaseUrl"];

            var resetLink =
                $"{baseUrl}/forgotPassword.html?email={encodedEmail}&token={encodedToken}";

            var path = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "resetPassword.html"
            );

            var pathHtml = await File.ReadAllTextAsync(path);

            var emailBody = pathHtml.Replace(
                "{{ResetLink}}",
                WebUtility.HtmlEncode(resetLink)
            );

            await _emailConfirm.SendEmail(
                user.Email!,
                "إعادة تعيين كلمة المرور",
                emailBody
            );
        }

        public async Task<bool> RemoveUser(string email)
        {
            var user=await _userManager.FindByEmailAsync(email);
            if(user is null)  return false;
            var result = await _userManager.DeleteAsync(user);
            if(result is null) return false;
            return true;
        }
        public async Task<string> CreateToken(User user)
        {
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Email, user.Email!));
            claims.Add(new Claim(ClaimTypes.Name, user.UserName!));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id!));
            claims.Add(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber!));
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            var SecretKey = _configuration["JWT:SecretKey"];
            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey!));
            var credent=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                         (
                            issuer: _configuration["JWT:issuer"],
                            audience: _configuration["JWT:audience"],
                            claims: claims,
                            expires: DateTime.UtcNow.AddDays(30),
                            signingCredentials: credent
                         );
            return new  JwtSecurityTokenHandler().WriteToken(token);
        }

        public string body(string link)
        {
            var emailBody = $@"
<!DOCTYPE html>
<html>
<body style='margin:0; padding:30px; background:#0f172a; font-family:Arial,sans-serif; text-align:center;'>

    <div style='max-width:500px; margin:auto; padding:35px 25px;
                background:#1e293b; border-radius:15px; color:white;'>

        <h1 style='color:#4ade80;'>Welcome!</h1>

        <p style='font-size:16px; line-height:1.8; color:#cbd5e1;'>
            Thank you for registering.
            Please confirm your email address by clicking the button below.
        </p>

        <a href='{link}'
           style='display:inline-block; margin-top:20px;
                  padding:15px 30px; background:#22c55e;
                  color:white; text-decoration:none;
                  border-radius:8px; font-weight:bold;'>
            Confirm Email
        </a>

        <p style='margin-top:30px; color:#94a3b8; font-size:13px;'>
            If you did not create this account, please ignore this email.
        </p>

        <p style='color:#64748b; font-size:12px;'>
            Developed by Khaled Hadad & Ahmed Abdeen
        </p>

    </div>
</body>
</html>";
            return emailBody;

          
        }

        public async Task<IdentityResult> ResetPasswordAsync(ResetPasswordDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "المستخدم غير موجود."
                    });
            }

            var result = await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.NewPassword
            );

            return result;
        }
    }
}
