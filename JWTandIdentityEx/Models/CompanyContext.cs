using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JWTandIdentityEx.Models
{
    public class CompanyContext:IdentityDbContext<AppUser>
    {
        public CompanyContext(DbContextOptions<CompanyContext> opt) : base(opt)
        { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Product>().HasData(
                 new Product() {ProductID=1,ProductName="Mouse",MfgName="Logitech",Price=550},
                 new Product() { ProductID =2, ProductName = "Keyboard", MfgName ="Intex", Price =950 }
                );
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<AppUser> AppUsers{ get; set; }
    }
}
