using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_Day2.Models;

namespace MVC_Day2.Database.Configration;

public class DepartmentConfigration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        
        builder.HasKey(c => c.Id);
        builder.Property(d => d.Department_Name).IsRequired().HasColumnName("Dep_Name").HasComment("Department_Name");
    }



}
