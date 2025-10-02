using Microsoft.EntityFrameworkCore;
using WebApiDemo2.Models;

namespace WebApiDemo2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public virtual DbSet<DodoModel> Dodos { get; set; }
    }
}
