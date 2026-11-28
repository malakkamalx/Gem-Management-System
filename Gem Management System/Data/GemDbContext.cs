using Gem_Management_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gem_Management_System.Data
{
    public class GemDbContext : DbContext
    {
        public GemDbContext(DbContextOptions<GemDbContext> options)
            : base(options)
        {   
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GemDbContext).Assembly);
        }
    }
}
