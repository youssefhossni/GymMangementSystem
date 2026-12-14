using GymMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymMangementSystem.Contexts
{
    public class GymDbContext :DbContext
    {


        public GymDbContext(DbContextOptions<GymDbContext> options):base(options)
      
        {
            
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

    }
}
