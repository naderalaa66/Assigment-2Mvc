using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Assigment_2Mvc.Context
{
    public class GymDbcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=SystmGyemas;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
      public  DbSet<Gymuser> _Gymuser { get; set; }
        public DbSet<Member> _Member { get; set; }
        public DbSet<Plan> _Plan { get; set; }
        public DbSet<Session> _Session { get; set; }
        public DbSet<Trainer> _Trainer { get; set; }
        public DbSet<Reletionshipplaingmemberf> memberships { get; set; }



    }
}