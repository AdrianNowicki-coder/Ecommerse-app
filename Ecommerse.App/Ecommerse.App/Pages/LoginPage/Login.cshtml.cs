using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ecommerse.App;
using Ecommerse.App.Entities;
using Microsoft.EntityFrameworkCore;
using static System.Net.WebRequestMethods;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Ecommerse.App.Enums;

namespace Ecommerse.App.Pages.LoginPage
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly Ecommerse.App.EcommerseContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginModel(Ecommerse.App.EcommerseContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult OnGet()
        {
            if (!string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Session.GetString("Username")))
            {
                return RedirectToPage("/Index"); // Przekierowanie do innej strony
            }

            return Page();
        }

        [BindProperty]
        public User User { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == User.Username);

            if (existingUser == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password");
                return Page();
            }

            if (existingUser.Password != User.Password)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password");
                return Page();
            }

            _httpContextAccessor.HttpContext.Session.SetString("Username", existingUser.Username.ToString());
            _httpContextAccessor.HttpContext.Session.SetString("UserId", existingUser.Id.ToString());
            _httpContextAccessor.HttpContext.Session.SetString("Role", existingUser.Role.ToString());

            return RedirectToPage("./Index");
        }
    }
}
