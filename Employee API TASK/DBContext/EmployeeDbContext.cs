using Employee_API_TASK.Model;
using Microsoft.EntityFrameworkCore;

namespace Employee_API_TASK.DBContext
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> option) : base(option)
        { 

        }

        public DbSet<Employee> Emptable { get; set; }
        
    }
}
