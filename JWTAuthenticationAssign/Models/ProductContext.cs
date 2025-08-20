using Microsoft.EntityFrameworkCore;

namespace JWTAuthenticationAssign.Models
{
    public class ProductContext : DbContext
    {
        
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public ProductContext(DbContextOptions<ProductContext> options) : base(options)
        {
        }
    }
    
}
