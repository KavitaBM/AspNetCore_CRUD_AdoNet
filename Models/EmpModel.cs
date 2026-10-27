using System.ComponentModel.DataAnnotations;

namespace AspNetCore_CRUD_AdoNet.Models
{
    public class EmpModel
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string Address { get; set; }
    }
}
