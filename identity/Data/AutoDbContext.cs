using identity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace identity.Data
{
    public class AutoDbContext : IdentityDbContext
    {
        public AutoDbContext(DbContextOptions<AutoDbContext> options) : base(options) { }
        public DbSet<Auto> Pokemons { get; set; }
    }
}
