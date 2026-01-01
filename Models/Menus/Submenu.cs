using System.ComponentModel.DataAnnotations;

namespace IdentityService.Models.Menus
{
    public class Submenu
    {

        [Key]
        public int subMenuId { get; set; }   

        public int menuId { get; set; } 
        public string submodule { get; set; }
        public string isActive { get; set; }
        public string createdBy { get; set; }
        public DateTime createdDate { get; set; } = DateTime.Now;

    }
}
