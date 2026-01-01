using IdentityService.Models.Menus;

namespace IdentityService.Models.Login
{
    public class UserInfo
    {
        
            public int Id { get; set; }
            public string empCode {get; set; }
            public string email { get; set; }
            public string phoneNumber { get; set; }
            public DateTime loginTime { get; set; }
            public string IpAddress {  get; set; }
       
       

        public List<string> Roles { get; set; }
        public List<Menu> Menus { get; set; }
    }

    }

