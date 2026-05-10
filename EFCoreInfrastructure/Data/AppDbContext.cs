using EFCoreDomain.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;


namespace EFCoreInfrastructure.Data
{
    public class AppDbContext : DbContext
    { 
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

   
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = inventory_db; Integrated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate = False; Application Intent = ReadWrite; Multi Subnet Failover = False; Command Timeout = 30");
            base.OnConfiguring(optionsBuilder);

        }
    }
    
}
