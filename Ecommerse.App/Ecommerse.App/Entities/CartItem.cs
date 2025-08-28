using System.ComponentModel.DataAnnotations;

namespace Ecommerse.App.Entities
{
    public class CartItem : BaseEnitity
    {
        [Required]
        public virtual Product Product { get; set; }

        public Guid UserID { get; set; }

        public int Quantity { get; set; }
    }
}
