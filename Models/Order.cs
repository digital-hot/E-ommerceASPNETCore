using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EСommerceASPNETCore.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        [Required]
        public string? UserId { get; set; }
        
        [ForeignKey("UserId")]
        public virtual AppUser? User { get; set; }
        
        [Required]
        public DateTime OrderDate { get; set; }

        public virtual ICollection<OrderDetail> OrderDetail { get; set; } = new List<OrderDetail>();
    }
}
