using Microsoft.EntityFrameworkCore;

namespace Pluralsight_ASPdotNET_2_SampleEmpty.Models
{
    public class BethanysPieShopDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public BethanysPieShopDbContext(DbContextOptions<BethanysPieShopDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Pie> Pies { get; set; }
    }
}
