using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ecommerse.App;
using Ecommerse.App.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerse.App.Pages.LoginPage
{
    [HasCorrectRole(sessionKey: "Role", requiredRole:["Admin"])]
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
        public User User { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Users.Add(User);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
