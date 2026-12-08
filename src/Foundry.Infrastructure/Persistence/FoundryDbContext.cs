using Microsoft.EntityFrameworkCore;

using Foundry.Domain.Models;
using Foundry.Infrastructure.Persistence.Configurations;

namespace Foundry.Infrastructure.Persistence
{
    public class FoundryDbContext : DbContext
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<WorkItem> WorkItems => Set<WorkItem>();

        public FoundryDbContext(DbContextOptions<FoundryDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProjectConfiguration());
            modelBuilder.ApplyConfiguration(new WorkItemConfiguration());
        }
    }
}
