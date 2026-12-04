using Microsoft.EntityFrameworkCore;

namespace ShopifyIntegration.Core.Data
{
    public class ShopifyIntegrationContext : DbContext
    {
        public ShopifyIntegrationContext(DbContextOptions<ShopifyIntegrationContext> options) : base(options)
        {
        }

        public DbSet<AccountEntity> AccountEntity { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
