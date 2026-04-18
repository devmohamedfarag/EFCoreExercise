using Microsoft.EntityFrameworkCore;

namespace EFCoreExercise
{
    public class ApplicationDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EF01G01;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public DbSet<Models.Book> Books { get; set; }
        public DbSet<Models.Author> Authors { get; set; }
    }
}
