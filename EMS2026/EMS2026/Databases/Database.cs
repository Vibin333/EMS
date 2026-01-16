using EMS2026.Model;
using Microsoft.EntityFrameworkCore;

namespace EMS2026.Databases
{
    public class Database:DbContext
    {
            public Database(DbContextOptions<Database> options) : base(options)
            {
            }

            public DbSet<Employee> Employees { get; set; }
    }
}
