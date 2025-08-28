using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ecommerse.App;
using Ecommerse.App.Entities;

namespace Ecommerse.App.Pages.CategoryPage
{
    [HasCorrectRole(sessionKey: "Role", requiredRole: ["Admin"])]
    public class CreateModel : PageModel
    {
        private readonly Ecommerse.App.EcommerseContext _context;

        public CreateModel(Ecommerse.App.EcommerseContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Category Category { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            _context.Categories.Add(Category);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
