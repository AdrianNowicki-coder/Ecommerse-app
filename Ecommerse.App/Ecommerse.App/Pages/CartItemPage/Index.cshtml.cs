using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ecommerse.App;
using Ecommerse.App.Entities;

namespace Ecommerse.App.Pages.CartItemPage
{
    [HasCorrectRole(sessionKey: "Role", requiredRole: ["Admin", "User"])]
    public class IndexModel : PageModel
    {
        private readonly Ecommerse.App.EcommerseContext _context;

        public IndexModel(Ecommerse.App.EcommerseContext context)
        {
            _context = context;
        }

        public IList<CartItem> CartItem { get;set; } = default!;

        public async Task OnGetAsync()
        {
            CartItem = await _context.CartItems
                .Include(p => p.Product)
                .ToListAsync();
        }
    }
}
