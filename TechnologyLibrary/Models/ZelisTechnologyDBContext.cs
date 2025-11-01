using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyLibrary.Models
{
    public class ZelisTechnologyDBContext : DbContext
    {
        public ZelisTechnologyDBContext()
        {

        }
        public ZelisTechnologyDBContext(DbContextOptions<ZelisTechnologyDBContext> options) : base(options)
        {

        }
        public DbSet<Technology> Technologies { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;database=ZelisTechnologyDB;Integrated Security=True");
        }

    }
}
