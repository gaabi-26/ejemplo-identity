using identity.Models;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace identity.Data
{
    public class AutoDbContext: DbContext
    {
        public AutoDbContext(DbContextOptions<AutoDbContext> options) : base(options) { }
        public DbSet<Auto> Pokemons { get; set; }
    }
}
