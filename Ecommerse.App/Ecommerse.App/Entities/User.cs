using Ecommerse.App.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Ecommerse.App.Entities
{
    [Index(nameof(Username), IsUnique = true)]
    public class User: BaseEnitity
    {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]

        public string Role { get; set; }

    }
}
