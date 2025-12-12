/* CLASS: ApplicationDbContext
 * CREATED: 2025-12-10
 * DESC: This class serves as the database context for the application, managing entity configurations and database connections.
 * AUTHOR: Robin von Neustayn
 * - Usage without explicit permission from the Author(s) is prohibited. - Copyright (c) 2025
 */

using Leno490.Models.Dbo;
using System.Linq;

using Microsoft.EntityFrameworkCore;


// dotnet ef migrations add Initial --startup-project .\Demo_Leno490\ --project .\Leno490.Data\ --context ApplicationDbContext

namespace Leno490.Data
{
    /// <summary>
    /// Database context for the application
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions contextOptions) : base(contextOptions)
        {
        }

        // RELATION DEFINITION
        public DbSet<MarketplaceDbo> Marketplaces { get; set; }
        public DbSet<ProductGroupDbo> ProductGroups { get; set; }
        public DbSet<FeeRulesDbo> FeeRules { get; set; }

        // RELATION CONFIGURATION
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MarketplaceDbo>().
                HasMany(m => m.ProductGroups).
                WithMany(p => p.Marketplaces);

            modelBuilder.Entity<FeeRulesDbo>()
                .HasOne(f => f.ProductGroups);
        }
    }
}
