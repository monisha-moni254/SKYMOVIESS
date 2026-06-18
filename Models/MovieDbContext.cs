using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.Reflection.Emit;

namespace SKYMOVIESS.Models
{
    public class MovieDbContext:IdentityDbContext<ApplicationUser>
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=MONISHA\\MSSQLSERVER01;Integrated Security=True;Trust Server Certificate=True;" +
                "Initial Catalog=SkyMoviess");
        }


        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);
            mb.Entity<Show>(b =>
            {
                b.HasOne<MovieDetail>()
                .WithMany()
                .HasForeignKey(f => f.MovieId);
            });



        }
        public DbSet<MovieDetail> Movies { get; set; }

        public DbSet<Show> Shows1 { get; set; }
        public DbSet<Booking> Bookings { get; set; }

    }
}
