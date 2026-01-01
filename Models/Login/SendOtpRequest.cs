using System.ComponentModel.DataAnnotations;

namespace IdentityService.Models.Login
{
    public class SendOtpRequest
    {
        [Required]

        public string Email { get; set; }
        public string Phone { get; set; }



    }
}
