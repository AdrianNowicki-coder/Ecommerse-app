using Ecommerse.App.Validations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerse.App.Entities
{
    public class Product: BaseEnitity
    {
        [Required]
        [NoCensoredWords]
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryID { get; set; }
        public virtual Category Category { get; set; }
    }
}
