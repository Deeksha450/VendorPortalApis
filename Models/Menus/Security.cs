using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace IdentityService.Models.Menus
{
    public class Security
    {
        // role wise maped
        [Key]
        public int Id { get; set; }
        public string RoleId { get; set; }   //AspNetRoles 
        public int MenuId { get; set; }
        public Menu Menu { get; set; } 

        public bool CanView { get; set; }
    }
}

