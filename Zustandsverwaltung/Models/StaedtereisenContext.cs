using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace Zustandsverwaltung.Models
{
    public class StaedtereisenContext : DbContext
    {
        public StaedtereisenContext(DbContextOptions<StaedtereisenContext> options)
            : base(options)
        {
        }

        public DbSet<Bundesland> Bundeslaender { get; set; }
        public DbSet<Stadt> Staedte { get; set; }
        public DbSet<Attraktion> Attraktionen { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bundesland>().ToTable("Bundesland");
            modelBuilder.Entity<Stadt>().ToTable("Stadt");
            modelBuilder.Entity<Attraktion>().ToTable("Attraktion");

            modelBuilder.Entity<Stadt>()
                .HasOne(s => s.Bundesland)
                .WithMany(b => b.Staedte)
                .HasForeignKey(s => s.BundeslandId);

            modelBuilder.Entity<Attraktion>()
                .HasOne(a => a.Stadt)
                .WithMany(s => s.Attraktionen)
                .HasForeignKey(a => a.StadtId);
        }
    }
}
