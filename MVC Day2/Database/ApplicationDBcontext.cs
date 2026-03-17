using Microsoft.EntityFrameworkCore;
using MVC_Day2.Database.Configration;
using MVC_Day2.Models;

namespace MVC_Day2.Database;

public class ApplicationDBcontext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Initial Catalog=MvcEmployee;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        new EmployeeConfigration().Configure(modelBuilder.Entity<Employee>());
    }
    public DbSet<Employee> Employees { get; set; }
}
