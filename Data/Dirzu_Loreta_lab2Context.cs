using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Dirzu_Loreta_lab2.Models;

namespace Dirzu_Loreta_lab2.Data
{
    public class Dirzu_Loreta_lab2Context : DbContext
    {
        public Dirzu_Loreta_lab2Context (DbContextOptions<Dirzu_Loreta_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Dirzu_Loreta_lab2.Models.Book> Book { get; set; } = default!;
    }
}
