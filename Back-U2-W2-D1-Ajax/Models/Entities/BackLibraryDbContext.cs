using Microsoft.EntityFrameworkCore;

namespace Back_U2_W2_D1_Ajax.Models.Entities
{
    public class BackLibraryDbContext:DbContext
    {
        public BackLibraryDbContext(DbContextOptions<BackLibraryDbContext> options) : base(options)
        {

        }
        public DbSet<Studente> Studente { get; set; }
    }
}
