using Microsoft.EntityFrameworkCore;
using System.Net;
using webrestfullapi.domain.Enitities;

namespace webrestfullapi.infrastructure
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext() { }

        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

        #region METHODS
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

                optionsBuilder.UseSqlServer(@"User ID='ad-6920';Password='P@ssword01';Initial Catalog=DbSSIS;Server=10.192.1.150;Encrypt=false;Trusted_Connection=False");
            }

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Product>(a =>
            {
                a.Property<int>("ProductId");
                a.HasKey("ProductId");
            });


            base.OnModelCreating(modelBuilder);
        }


        #endregion

            #region DBSET

        public DbSet<Product> Products { get; set; }

        #endregion

    }
}
