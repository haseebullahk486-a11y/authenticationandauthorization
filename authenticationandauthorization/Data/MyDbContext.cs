using authenticationandauthorization.Models;
using authenticationandauthorization.SeedData;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace authenticationandauthorization.Data
{
    public class MyDbContext:IdentityDbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options)
          : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring((DbContextOptionsBuilder)optionsBuilder);
         
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);  // Always call this first

            // Call your seed method here
            modelBuilder.Seed();
        }
        public DbSet<User> users { get; set; }
    }
}
