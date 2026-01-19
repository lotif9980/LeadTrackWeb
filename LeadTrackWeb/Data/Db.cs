using LeadTrackWeb.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LeadTrackWeb.Data
{
    public class Db:DbContext
    {
        public static string ConnectionString = "Server=localhost;Database=LeadTrack;User Id=sa;Password=Test_123;Encrypt=False";

 

        public Db()
        {

        }

        public Db(DbContextOptions<Db> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }

        public DbSet<Zone> Zones { get; set; }
        public DbSet<Busines> Business { get; set; }
        public DbSet<LeadCustomer> LeadCustomers { get; set; }
        public DbSet<LeadCustomerFollowUp> LeadCustomerFollowUps {  get; set; }
        public DbSet<Menu> Menus { get; set; }

    }
}
