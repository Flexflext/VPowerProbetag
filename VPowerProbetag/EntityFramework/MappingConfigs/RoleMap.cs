using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Validation;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class RoleMap : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Role");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RoleName).IsRequired().HasMaxLength(AccountLimits.RoleName);
            builder.HasIndex(x => x.RoleName).IsUnique();
        }
    }
}
