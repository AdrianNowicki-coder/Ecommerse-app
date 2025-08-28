using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ecommerse.App;
using Ecommerse.App.Entities;

namespace Ecommerse.App.Pages.LoginPage
{
    [HasCorrectRole(sessionKey: "Role", requiredRole: ["Admin", "User"])]
    public class IndexModel : PageModel
    {
        private readonly Ecommerse.App.EcommerseContext _context;

        public IndexModel(Ecommerse.App.EcommerseContext context)
        {
            _context = context;
        }

        public IList<User> User { get;set; } = default!;

        public async Task OnGetAsync()
        {
            User = await _context.Users.ToListAsync();
        }
    }
}
