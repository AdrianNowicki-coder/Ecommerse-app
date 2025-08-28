using Ecommerse.App.Entities;

namespace Ecommerse.App.Repositories
{
    public class CartItemRepository: BaseRepository<CartItem>
    {
        public CartItemRepository(EcommerseContext context) : base(context) { }
    }
}
