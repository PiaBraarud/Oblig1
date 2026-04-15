using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Oblig1.Models;

namespace Oblig1.Data
{
    public class Oblig1Context : DbContext
    {
        public Oblig1Context (DbContextOptions<Oblig1Context> options)
            : base(options)
        {
        }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}