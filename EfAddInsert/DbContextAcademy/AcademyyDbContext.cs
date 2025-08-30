using EfAddInsert.Entites;
using Microsoft.EntityFrameworkCore;

namespace EfAddInsert.DbContextAcademy;

class AcademyDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = AcademyyDatabase; Integrated Security = True; Connect Timeout = 30; Encrypt = False; Trust Server Certificate = False;");
        base.OnConfiguring(optionsBuilder);
    }
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Group> Groups { get; set; }



}