using IdentityService.Models.Login;
using IdentityService.Models.Menus;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Rest.Verify.V2.Service;



namespace IdentityService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;


        public LoginController(UserManager<ApplicationUser> userManager,IConfiguration config, ApplicationDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _config=config;
            _context = context;
            _roleManager = roleManager;

        }
        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            var roles = _roleManager.Roles
                .Select(r => new
                {
                    id = r.Id,
                    name = r.Name
                })
                .ToList();

            return Ok(roles);
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] ApplicationUser model)
        {
            try { 
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                return BadRequest("User already exists");
                if (!string.IsNullOrEmpty(model.PhoneNumber))
                {
                    var existingUserByPhone = _userManager.Users
                        .FirstOrDefault(u => u.PhoneNumber == model.PhoneNumber);

                    if (existingUserByPhone != null)
                        return BadRequest("Phone number already exists");
                }
                ;

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                PhoneNumberConfirmed = true,
                firstName = model.firstName,
                lastName = model.lastName,
                empCode = model.empCode
            };

           
            var result = await _userManager.CreateAsync(user, model.password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);
            //await _userManager.AddToRoleAsync(user, role.Name);
            return Ok(new { message = "User registered successfully" });
        }
            catch (Exception ex)
            {
              

                return StatusCode(500, new { message = "An error occurred while registering the user.", detail = ex.Message });
            }
        }


        [HttpPost("login")]
        //public async Task<IActionResult> Login(LoginRequest model)
        //{
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //            return BadRequest(ModelState);

        //        var user = await _userManager.FindByEmailAsync(model.Email);
        //        if (user == null)
        //            return Unauthorized(new { message = "Invalid email" });

        //        var isValid = await _userManager.CheckPasswordAsync(user, model.Password);
        //        if (!isValid)
        //            return Unauthorized(new { message = "Invalid password" });

        //        var roles = await _userManager.GetRolesAsync(user);

        //        var accessToken = GenerateJwtToken(user, roles);
        //        var refreshToken = GenerateRefreshToken(user);

        //        return Ok(new
        //        {
        //            token = accessToken,
        //            refreshToken = refreshToken,
        //            user = new
        //            {
        //                user.Email,
        //                user.firstName,
        //                user.lastName,
        //                user.empCode,
        //               roles
        //            }
        //        });
        //    }
        //    catch (Exception ex)
        //    {


        //        return StatusCode(StatusCodes.Status500InternalServerError,
        //            new
        //            {
        //                message = "Something went wrong while logging in",
        //                error = ex.Message   
        //            });
        //    }
        //}




        public async Task<IActionResult> Login(LoginRequest model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                    return Unauthorized("Invalid email");

                var isValid = await _userManager.CheckPasswordAsync(user, model.Password);
                if (!isValid)
                    return Unauthorized("Invalid password");

                var roles = await _userManager.GetRolesAsync(user);
                var roleName = roles.FirstOrDefault();

                var accessToken = GenerateJwtToken(user, roles);
                var refreshToken = GenerateRefreshToken(user);

                // Fetch menus for this role
                var menus = new List<Menu>();
                if (!string.IsNullOrEmpty(roleName))
                {
                    var roleEntity = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
                    if (roleEntity != null)
                    {
                        var securityMenus = await _context.Security
                            .Where(s => s.RoleId == roleEntity.Id && s.CanView)
                            .Include(s => s.Menu)
                                .ThenInclude(m => m.SubMenus)
                            .Select(s => s.Menu)
                            .ToListAsync();

                        menus = securityMenus.Select(m => new Menu
                        {
                            moduleName = m.moduleName,
                            SubMenus = m.SubMenus.Select(s => new Submenu { submodule = s.submodule }).ToList()
                        }).ToList();
                    }
                }

                return Ok(new
                {
                    token = accessToken,
                    refreshToken = refreshToken,
                    user = new
                    {
                        user.Email,
                        user.firstName,
                        user.lastName,
                        user.empCode,
                        role = roles,
                        menus = menus.Select(m => new
                        {
                            moduleName = m.moduleName,
                            submenus = m.SubMenus.Select(s => new { submodule = s.submodule })
                        })
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Something Went Wrong.",
                    detail = ex.Message
                });
            }
        }
        //[HttpPost("send-otp")]
        //public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
        //{
        //    if (string.IsNullOrEmpty(request.Email) && string.IsNullOrEmpty(request.Phone))
        //        return BadRequest("Email or Phone number is required");

        //    // Find user by email or phone
        //    ApplicationUser user = null;
        //    if (!string.IsNullOrEmpty(request.Email))
        //        user = await _userManager.FindByEmailAsync(request.Email);
        //    else if (!string.IsNullOrEmpty(request.Phone))
        //        user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.Phone);

        //    if (user == null)
        //        return Unauthorized("User not found");

        //    TwilioClient.Init(
        //        _config["Twilio:AccountSid"],
        //        _config["Twilio:AuthToken"]
        //    );

        //    string channel;
        //    string to;

        //    if (!string.IsNullOrEmpty(request.Email))
        //    {
        //        channel = "email";
        //        to = request.Email;
        //    }
        //    else
        //    {
        //        channel = "sms";
        //        to = request.Email;
        //    }

        //    var verification = await VerificationResource.CreateAsync(
        //        pathServiceSid: _config["Twilio:VerifyServiceSid"],
        //        to: to,
        //        channel: channel
        //    );

        //    return Ok($"OTP sent successfully via {channel}");
        //}


        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
        {
            if (string.IsNullOrEmpty(request.Email))
                return BadRequest("Email is required");

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return Unauthorized("User not found");

            TwilioClient.Init(
                _config["Twilio:AccountSid"],
                _config["Twilio:AuthToken"]
            );

            //var verification = await VerificationResource.CreateAsync(
            //    pathServiceSid: _config["Twilio:VerifyServiceSid"], 
            //    to: request.Email,
            //    channel: "email"
            //);
            var message = await MessageResource.CreateAsync(
           from: new Twilio.Types.PhoneNumber("+16592157924"),
           body: "Hi there",
           to: new Twilio.Types.PhoneNumber("+919354370083"));
            return Ok("OTP sent successfully to phone number");




            }
        
            [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] UserOtp model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized("Invalid user");

            TwilioClient.Init(
                _config["Twilio:AccountSid"],
                _config["Twilio:AuthToken"]
            );

            var result = await VerificationCheckResource.CreateAsync(
                to: model.Email,
                code: model.Otp,
                pathServiceSid: _config["Twilio:VerifyServiceSid"]
            );

            if (result.Status != "approved")
                return Unauthorized("Invalid OTP");

            var roles = await _userManager.GetRolesAsync(user);
            var token = GenerateJwtToken(user, roles);

            return Ok(new
            {
                token,
                user.Email,
                user.firstName,
                user.lastName,
                roles
            });
        }


        private void SaveLoginHistory(ApplicationUser user)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                ipAddress = Request.Headers["X-Forwarded-For"];

            _context.UserInfo.Add(new UserInfo
            {
                empCode = user.Id,
                email = user.Email,
                phoneNumber = user.PhoneNumber,
                loginTime = DateTime.UtcNow,
                IpAddress = ipAddress
            });

            _context.SaveChanges();
        }
        private string GenerateJwtToken(ApplicationUser user, IList<string> roles)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim("FirstName", user.firstName ?? ""),
        new Claim("LastName", user.lastName ?? ""),
        new Claim("EmpCode", user.empCode ?? ""),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        private string GenerateRefreshToken(ApplicationUser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7), 
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                    return BadRequest("Email is required.");

                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                    return BadRequest("User with this email does not exist.");

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var frontendUrl = _config["FrontendURL"];
                var resetLink = $"{frontendUrl}/reset-password?email={user.Email}&token={Uri.EscapeDataString(token)}";

                await SendResetEmail(user.Email, resetLink);

                return Ok("Password reset link has been sent to your email.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        private async Task SendResetEmail(string toEmail, string resetLink)
        {
            using var smtp = new System.Net.Mail.SmtpClient("smtp.yourserver.com")
            {
                Port = 587,
                Credentials = new System.Net.NetworkCredential("your_email", "your_password"),
                EnableSsl = true,
            };

            var message = new System.Net.Mail.MailMessage("no-reply@yourapp.com", toEmail)
            {
                Subject = "Password Reset",
                Body = $"Click here to reset your password: {resetLink}",
                IsBodyHtml = true
            };

            await smtp.SendMailAsync(message);
        }
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(string email, string token, string newPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(newPassword))
                    return BadRequest("Email, token, and new password are required.");

                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                    return BadRequest("User does not exist.");

                var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(errors);
                }

                return Ok("Password has been reset successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
       





    }





}
