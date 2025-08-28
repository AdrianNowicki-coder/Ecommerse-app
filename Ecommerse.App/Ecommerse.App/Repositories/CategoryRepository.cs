using Ecommerse.App.Entities;

namespace Ecommerse.App.Repositories
{
    public class CategoryRepository : BaseRepository<Category>
    {
        public CategoryRepository(EcommerseContext context) : base(context)
        {
        }
    }
}
