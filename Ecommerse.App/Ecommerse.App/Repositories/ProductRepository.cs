using Ecommerse.App.Entities;

namespace Ecommerse.App.Repositories
{
    public class ProductRepository : BaseRepository<Product>
    {
        public ProductRepository(EcommerseContext context) : base(context)
        {
        }
    }
}
