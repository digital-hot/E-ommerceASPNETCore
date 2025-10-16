using System.ComponentModel.DataAnnotations;

namespace EСommerceASPNETCore.Models
{
    public class Category
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Назва категорії є обов'язковою")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        [Display(Name = "Назва категорії")]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Опис")]
        public string Description { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
