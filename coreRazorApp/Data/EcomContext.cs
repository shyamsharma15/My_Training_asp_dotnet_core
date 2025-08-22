using coreRazorApp.Models;
using Microsoft.EntityFrameworkCore;

namespace coreRazorApp.Data
{
    public class EcomContext:DbContext
    {
        public EcomContext(DbContextOptions<EcomContext> options): base(options)
        {

        }

        public DbSet<Category> Categories { get; set; } 
        public DbSet<Product> Products { get; set; }

    }
}
