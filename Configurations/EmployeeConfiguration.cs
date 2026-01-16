using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticket4.Models;

namespace Ticket4.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(256);
            builder.Property(p => p.ImageUrl).IsRequired().HasMaxLength(256);

            builder.HasOne(p => p.Branch).WithMany(p => p.Employees)
                .HasForeignKey(p => p.BranchId).HasPrincipalKey(p => p.Id)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
