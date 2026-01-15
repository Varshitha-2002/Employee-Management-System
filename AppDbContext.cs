using System.Data.Entity;

namespace EmployeeForm.Models
{
    public class AppDbContext : DbContext
    {
        // default connection (change name if your connection string is different)
        public AppDbContext() : base("DefaultConnection") { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeOption> EmployeeOptions { get; set; }

        // optional: fluent mapping
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Example: if you want table names different or cascade behavior, configure here.
        }
    }
}
