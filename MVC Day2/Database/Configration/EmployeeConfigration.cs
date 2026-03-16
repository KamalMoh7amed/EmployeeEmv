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
    }



}
