using Microsoft.EntityFrameworkCore;
using Lia_ippgift.src.Events;
using Lia_ippgift.src.Ctaegories;

namespace Lia_ippgift.src.Data
{
    public class Dbcontext : DbContext
    {
        public Dbcontext(DbContextOptions<Dbcontext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Event>()
                .HasOne(e => e.Category)         
                .WithMany(c => c.Events)         
                .HasForeignKey(e => e.CategoryId)  
                .OnDelete(DeleteBehavior.Cascade);  

            
            modelBuilder.Entity<Category>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Event>()
                .Property(e => e.EventName)
                .IsRequired()
                .HasMaxLength(200);
        }
    }
}
