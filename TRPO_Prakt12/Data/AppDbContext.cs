using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRPO_Prakt12.Models;

namespace TRPO_Prakt12.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users {  get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<InterestGroup> InterestGroups { get; set; }
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Server=localhost;Database=TRPO_Prakt13_db;TrustServerCertificate=True;Trusted_Connection=True; Encrypt=True;");
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=TRPO_Prakt13_db;User Id=student_08;Password=student_08;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(s => s.UserProfile)
                .WithOne(s => s.User)
                .HasForeignKey<UserProfile>(up => up.UserId);

            modelBuilder.Entity<Role>()
                .HasMany(r => r.Users)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<UserInterestGroup>()
                .HasKey(ui => new { ui.UserId, ui.InterestGroupId });

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(ui => ui.User)
                .WithMany(u => u.UserInterestGroups)
                .HasForeignKey(ui => ui.UserId);

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(ui => ui.InterestGroup)
                .WithMany(i => i.UserInterestGroups)
                .HasForeignKey(ui=>ui.InterestGroupId);
        }
    }
}
