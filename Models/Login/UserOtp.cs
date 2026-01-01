using System.ComponentModel.DataAnnotations;

namespace IdentityService.Models.Login
{
    public class UserOtp
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Otp { get; set; }
    }
}
