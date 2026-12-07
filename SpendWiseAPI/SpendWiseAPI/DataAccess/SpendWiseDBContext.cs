using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using SpendWiseAPI.Models;

namespace SpendWiseAPI.DataAccess
{
    public class SpendWiseDBContext : DbContext
    {
        public SpendWiseDBContext()
        { 
        }
        public SpendWiseDBContext(DbContextOptions<SpendWiseDBContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connString= "Server =.\\SQLEXPRESS; Database = SpendWise; Trusted_Connection = True; TrustServerCertificate = True; ";
            optionsBuilder.UseSqlServer(connString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public virtual DbSet<ExpenseCategory> ExpenseCategory { get; set; }
        public virtual DbSet<Employee> Employee{ get; set; }
        public virtual DbSet<Expense> Expense{ get; set; }
    }
}
