using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stor.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [DisplayName("الاسم")]
        public string Name { get; set; }
        [Required]
        [DisplayName("السعر")]
        public decimal Price { get; set; }
        [DisplayName("الوصف")]
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public int CategoryId { get; set; }
        [NotMapped]
        public IFormFile clientFileprod { get; set; }
        public Category? Category { get; set; }  

    }
}
