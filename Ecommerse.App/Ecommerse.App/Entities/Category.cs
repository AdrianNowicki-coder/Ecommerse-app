using Ecommerse.App.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.App.Entities
{
    public class Category: BaseEnitity
    {
        [NoCensoredWords]
        public string Name { get; set; }
        public IEnumerable<Product> Products { get; set;}
    }
}
