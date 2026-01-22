using Microsoft.EntityFrameworkCore;
using FinalExamWebbApp.Models;
namespace FinalExamWebbApp.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Team> Teams { get; set; }  
    }
}
