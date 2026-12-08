using Microsoft.EntityFrameworkCore;

using Foundry.Domain.Models;
using Foundry.Infrastructure.Identity;
using Foundry.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Foundry.Infrastructure.Persistence
{
    public class FoundryDbContext : IdentityDbContext<IdentityUser>
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<WorkItem> WorkItems => Set<WorkItem>();
        internal DbSet<OwnerSession> OwnerSessions => Set<OwnerSession>();

        public FoundryDbContext(DbContextOptions<FoundryDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProjectConfiguration());
            modelBuilder.ApplyConfiguration(new WorkItemConfiguration());
            modelBuilder.Entity<OwnerSession>(session =>
            {
                session.HasKey(item => item.TokenHash);
                session.Property(item => item.TokenHash).HasMaxLength(64).IsUnicode(false);
                session.HasOne<IdentityUser>().WithMany().HasForeignKey(item => item.UserId);
                session.HasIndex(item => item.ExpiresAt);
            });
        }
    }
}
