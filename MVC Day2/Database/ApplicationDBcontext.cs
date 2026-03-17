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
        modelBuilder.Entity<Department>().HasData(new Department { Id = 1, Department_Name = "Software" ,CreateOn=new DateTime(2026,1,1)});
        modelBuilder.Entity<Department>().HasData(new Department { Id = 2, Department_Name = "Business",CreateOn = new DateTime(2026, 1, 1) });
        modelBuilder.Entity<Department>().HasData(new Department { Id = 3, Department_Name = "Seals", CreateOn = new DateTime(2026, 1, 1) });
        new EmployeeConfigration().Configure(modelBuilder.Entity<Employee>());
        new DepartmentConfigration().Configure(modelBuilder.Entity<Department>());
    }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
}
