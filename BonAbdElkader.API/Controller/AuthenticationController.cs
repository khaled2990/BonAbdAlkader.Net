using ServicesLayer.Abstraction;
using DomainLayer.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Win32;
using System.Text;
using ServicesLayer.Dto.Users;

namespace BinAbdElkader.API.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        private readonly UserManager<User> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AuthenticationController(IServiceManager serviceManager
            , UserManager<User> userManager ,
             IWebHostEnvironment webHostEnvironment)
        {
            _serviceManager = serviceManager;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register(UserRegister userRegister)
        {
           
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                var user = await _serviceManager.authenticationService().Register(userRegister, baseUrl);
                return Ok(user);
            
        }
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(UserLogin userLogin)
        {
         
                var user = await _serviceManager.authenticationService().Login(userLogin);
                return Ok(user);
          
        }
        [HttpGet("confirmEmail")]
        public async Task<ActionResult> ConfirmEmail(string userId, string token)
        {
            try
            {
                var user=await _userManager.FindByIdAsync(userId);
                if (user is null) return BadRequest("Invalid token");
                var detoken =WebEncoders.Base64UrlDecode(token);
                var originalToken=Encoding.UTF8.GetString(detoken);
                var resultConfirm=await _userManager.ConfirmEmailAsync(user, originalToken);
                if (resultConfirm.Succeeded)
                    return Redirect("/emailConfirmed.html");
               
                return Redirect("/emailFailed.html");

            }
            catch (Exception ex)
            {
                return StatusCode(400, new
                {
                    Message = "Error",
                    Error = ex.Message

                });
            }
        }
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
          
                await _serviceManager.authenticationService().ForgotPassword(model);

                return Ok(new
                {
                    message = "إذا كان البريد الإلكتروني مسجلًا، فستصلك رسالة لإعادة تعيين كلمة المرور."
                });
           
        }
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            
                var result = await _serviceManager.authenticationService().ResetPasswordAsync(model);

                if (!result.Succeeded)
                {
                    return BadRequest(new
                    {
                        message = "تعذر تغيير كلمة المرور.",
                        errors = result.Errors.Select(e => new
                        {
                            e.Code,
                            e.Description
                        })
                    });
                }

                return Ok(new
                {
                    message = "تم تغيير كلمة المرور بنجاح."
                });
           
            
        }

        [Authorize(Roles = "superAdmin")]
        [HttpDelete]
        public async Task<ActionResult<bool>> RemoveUser(string email)
        {
            
                var result = await _serviceManager.authenticationService().RemoveUser(email);

                return Ok(result);
           
        }

      
    }
}
