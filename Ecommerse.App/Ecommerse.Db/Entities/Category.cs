using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.Db.Entities
{
    public class Category: BaseEnitity
    {
        public string Name { get; set; }
        public IEnumerable<Product> Products { get; set;}
    }
}
