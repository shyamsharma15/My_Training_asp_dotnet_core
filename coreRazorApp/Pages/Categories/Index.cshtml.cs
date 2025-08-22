using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using coreRazorApp.Data;
using coreRazorApp.Models;

namespace coreRazorApp.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly coreRazorApp.Data.EcomContext _context;

        public IndexModel(coreRazorApp.Data.EcomContext context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Category = await _context.Categories.ToListAsync();
        }
    }
}
