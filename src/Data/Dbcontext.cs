using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Lia_ippgift.src.Events;
using Lia_ippgift.src.Ctaegories;


namespace Lia_ippgift.src.Data
{
    public class Dbcontext : DbContext
    {
        public Dbcontext(DbContextOptions<Dbcontext> options) : base(options)
        { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }


    }
}
