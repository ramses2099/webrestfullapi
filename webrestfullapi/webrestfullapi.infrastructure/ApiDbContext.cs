using Microsoft.EntityFrameworkCore;
using System.Net;
using webrestfullapi.domain.Enitities;
using Microsoft.Extensions.Logging;

namespace webrestfullapi.infrastructure
{
    public class ApiDbContext : DbContext
    {

        private readonly ILogger<ApiDbContext> _logger;

        public ApiDbContext() { }

        public ApiDbContext(DbContextOptions<ApiDbContext> options, ILogger<ApiDbContext> logger) : base(options)
        {

            this._logger = logger;
            _logger.LogDebug("DbContext created.");
        }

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
                a.Property<int>("ProdId");
                a.HasKey("ProdId");
            });


            base.OnModelCreating(modelBuilder);
        }


        #endregion

        #region DBSET

        public DbSet<Product> Products { get; set; }

        #endregion

    }
}
