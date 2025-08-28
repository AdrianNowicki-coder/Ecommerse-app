using Ecommerse.Db.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.Db.Repositories
{
    public class CategoryRepository : BaseRepository<Category>
    {
        public CategoryRepository(EcommerseContext context) : base(context)
        {
        }
    }
}
