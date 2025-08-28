using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ecommerse.App;
using Ecommerse.App.Entities;

namespace Ecommerse.App.Pages.ProductPage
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
            ViewData["CategoryID"] = new SelectList(_context.Categories, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Product.Category");

            if (!ModelState.IsValid)
            {
                ViewData["CategoryID"] = new SelectList(_context.Categories, "Id", "Name");
                return Page();
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
