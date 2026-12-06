using Microsoft.EntityFrameworkCore;
using ProjectLabNV.Models;

namespace ProjectLabNV.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<QueueCustomer> QueueCustomers { get; set; }
    }
}
