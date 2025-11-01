using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainerLibrary.Models
{
    public class ZelisTrainerDBContext : DbContext
    {
        public ZelisTrainerDBContext()
        {

        }
        public ZelisTrainerDBContext(DbContextOptions<ZelisTrainerDBContext> options) : base(options)
        {

        }
        public DbSet<Trainer> Trainers { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;database=ZelisTrainerDB;Integrated Security=True");
        }

    }
}
