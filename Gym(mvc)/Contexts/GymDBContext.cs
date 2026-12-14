using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym_mvc_.Contexts
{
    public class GymDBContext:DbContext
    {

        public GymDBContext(DbContextOptions<GymDBContext> options) : base(options)
        {

        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=true;TrustServerCertificate=true");
        //}


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DbSet
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Members> Members { get; set; }

        public DbSet<Membership> Memberships { get; set; }

        public DbSet<Plan> Plans { get; set; }

        public DbSet<Session> Sessions { get; set; }
        #endregion



    }


}

        









