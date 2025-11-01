using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLibrary.Models
{
    public class ZelisEmployeeDBContext:DbContext
    {
        public ZelisEmployeeDBContext()
        {

        }
        public ZelisEmployeeDBContext(DbContextOptions<ZelisEmployeeDBContext> options) : base(options) 
        { 
        
        }
        public DbSet<Employee> Employees { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;database=ZelisEmployeeDB;Integrated Security=True");
        }

    }
}
