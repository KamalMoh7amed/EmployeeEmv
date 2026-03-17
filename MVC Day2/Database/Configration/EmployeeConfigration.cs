using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Day2.Models;

namespace MVC_Day2.Database.Configration;

public class EmployeeConfigration:IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
       
        builder.HasKey(c => c.id);
        builder.Property(d => d.FirstName).IsRequired().HasColumnName("FName").HasComment("EnterFristname");
        builder.Property(d => d.LastName).HasMaxLength(120).IsRequired().HasColumnName("LName").HasComment("EnterLastname"); ;
        builder.Property(d=>d.Title).HasComment("EnterTitle");
        builder.HasOne(c => c.department).WithMany(c => c.employees)
            .HasPrincipalKey(c=>c.Id).HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.Cascade); ;
        builder.HasQueryFilter(c => !c.IsDeleted);
    }



}
