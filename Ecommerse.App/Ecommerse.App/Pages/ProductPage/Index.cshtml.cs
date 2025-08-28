using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Ecommerse.App;
using Ecommerse.App.Entities;

namespace Ecommerse.App.Pages.ProductPage
{
    public class IndexModel : PageModel
    {
        private readonly EcommerseContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IndexModel(EcommerseContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _httpContextAccessor = accessor;
        }

        public IList<Product> Product { get; set; } = default!;
        public IList<Category> Categories { get; set; } = default!;
        [BindProperty(SupportsGet = true)]
        public Guid? SelectedCategoryId { get; set; }
        public async Task OnGetAsync()
        {
            Categories = await _context.Categories.ToListAsync();

            if (SelectedCategoryId.HasValue)
            {
                Product = await _context.Products.Include(x => x.Category).
                    Where(p => p.CategoryID == SelectedCategoryId).ToListAsync();
            }
            else
            {
                Product = await _context.Products
                .Include(p => p.Category).ToListAsync();
            }
        }
    }
}


