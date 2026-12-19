using Microsoft.EntityFrameworkCore;
using TrasfolwerStudentsApp.Entities;

namespace TrasfolwerStudentsApp.Data;

public class StudentDbContext:DbContext
{
    public DbSet<Student>Students{get;set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if(!optionsBuilder.IsConfigured)
        {
            string connectionString="Server=localhost;Port=3306;Database=college;User ID=root;Password=password;";
            optionsBuilder.UseMySQL(connectionString);
        }
    }
}