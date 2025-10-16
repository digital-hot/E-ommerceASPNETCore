using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EСommerceASPNETCore.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Назва продукту є обов'язковою")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        [Display(Name = "Назва продукту")]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Опис")]
        public string? Description { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більшою за 0")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Ціна")]
        public decimal Price { get; set; }

        [Display(Name = "URL зображення")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Категорія")]
        public int CategoryId { get; set; }
        
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
    }
}
