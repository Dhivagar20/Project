using Microsoft.EntityFrameworkCore;
using Project.Models.Docter;

namespace Project.Data
{
    public class DocterDbContext : DbContext

    {
        public DocterDbContext(DbContextOptions<DocterDbContext> options) : base(options)
        {  
        }    

        public DbSet<Docter> Docter { get; set; }
    }
}
