using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace IdentityService.Models.Menus
{
    public class Menu
    {
        [Key]
         public int menuId { get; set; }
         public string moduleName { get; set; }
         public string isActive { get; set; }
        //public string type { get; set; }
        public string createdBy { get; set; }
        public DateTime createdDate { get; set; }

        public ICollection<Submenu> SubMenus { get; set; }
        [JsonIgnore]

        public ICollection<Security> Securities { get; set; }




    }
}
