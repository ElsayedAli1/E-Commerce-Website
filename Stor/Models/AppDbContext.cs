using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Stor.Models
{
    public class AppDbContext:IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Review>  reviews{ get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<IdentityRole>().HasData(
               new IdentityRole
               {
                   Id = "f1e2d3c4-b5a6-7890-1234-abcdefabcdef", // ثابت
                   Name = "Admin",
                   NormalizedName = "ADMIN",
                   ConcurrencyStamp = "11111111-1111-1111-1111-111111111111" // ثابت
               },
               new IdentityRole
               {
                   Id = "aabbccdd-eeff-1122-3344-556677889900", // ثابت
                   Name = "User",
                   NormalizedName = "USER",
                   ConcurrencyStamp = "22222222-2222-2222-2222-222222222222" // ثابت
               })
            ;


            base.OnModelCreating(modelBuilder);
        }
    }
}
