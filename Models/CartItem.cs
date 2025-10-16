using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EСommerceASPNETCore.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public string CartId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [Range(1, 100, ErrorMessage = "Кількість повинна бути від 1 до 100")]
        public int Quantity { get; set; }

        public DateTime DateCreated { get; set; }
    }
}
