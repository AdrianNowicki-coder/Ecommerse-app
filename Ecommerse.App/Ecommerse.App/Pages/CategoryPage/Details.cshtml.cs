using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ecommerse.App;
using Ecommerse.App.Entities;

namespace Ecommerse.App.Pages.CategoryPage
{
    [HasCorrectRole(sessionKey: "Role", requiredRole: ["Admin", "User"])]
    public class DetailsModel : PageModel
    {
        private readonly Ecommerse.App.EcommerseContext _context;

        public DetailsModel(Ecommerse.App.EcommerseContext context)
        {
            _context = context;
        }

        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                Category = category;
            }
            return Page();
        }
    }
}
