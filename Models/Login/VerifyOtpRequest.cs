using Azure.Core;

namespace IdentityService.Models.Login
{
    public class VerifyOtpRequest
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string OtpHash { get; set; }
        public DateTime ExpiryTime { get; set; }
        public bool IsUsed { get; set; }

        public int AttemptCount { get; set; }
    }
}
