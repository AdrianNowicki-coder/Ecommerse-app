using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ecommerse.App;
using Ecommerse.App.Entities;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace Ecommerse.App.Pages.CartItemPage
{
    [HasCorrectRole(sessionKey: "Role", requiredRole: ["Admin", "User"])]
    public class addToCartModel : PageModel
    {
        private readonly Ecommerse.App.EcommerseContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public addToCartModel(Ecommerse.App.EcommerseContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _httpContextAccessor = accessor;
        }
        [BindProperty]
        public Product Product { get; set; } = default!;
        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            Product = product;
            return Page();
        }

        [BindProperty]
        public CartItem CartItem { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            var productId = Product.Id;

            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            var userId = _httpContextAccessor.HttpContext.Session.GetString("UserId");

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Product.Id == productId && ci.UserID.ToString() == userId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity++;
            }
            else
            {
                try
                {
                    var cartItem = new CartItem
                    {
                        Product = product,
                        UserID = Guid.Parse(userId),
                        Quantity = 1
                    };

                    _context.CartItems.Add(cartItem);
                }
                catch (Exception ex)
                {
                    return RedirectToPage("/Index");
                }

            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
