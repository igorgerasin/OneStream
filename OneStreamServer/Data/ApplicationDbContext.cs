
using Microsoft.EntityFrameworkCore;
using SharedLibrary;


namespace OneStreamServer.Data
{
    public class ApplicationDbContext : DbContext
    { 
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> RimanProducts { get; set; }
        //public DbSet<Category> Categories { get; set; }
    }
}
