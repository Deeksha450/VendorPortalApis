using System.ComponentModel.DataAnnotations;

namespace IdentityService.Models.Supplier
{
    public class BasicDetails
    {
        [Key]

        public int Id { get; set; }  
        public string firstName {  get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }


    }
}
