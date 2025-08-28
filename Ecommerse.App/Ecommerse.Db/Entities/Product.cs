using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.Db.Entities
{
    public class Product: BaseEnitity
    {
        [Required]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryID { get; set; }
        public virtual Category Category { get; set; }
    }
}
