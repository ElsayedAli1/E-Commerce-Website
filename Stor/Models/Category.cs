using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stor.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    
        public string? ImagePath { get; set; }
        public string? Description { get; set; }
        [NotMapped]
        public IFormFile clientFile { get; set; }
        public ICollection<Product>? products { get; set; }
    }
}
