using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class RoleToRightMap : IEntityTypeConfiguration<RoleToRight>
    {
        public void Configure(EntityTypeBuilder<RoleToRight> builder)
        {
            builder.ToTable("RoleToRight");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RoleId);
            builder.Property(x => x.RightId);

            builder.HasOne(x => x.RightNavigation)
                .WithMany(x => x.RoleToRightsNavigations)
                .HasForeignKey(x => x.RightId);

            builder.HasOne(x => x.RoleNavigation)
                .WithMany(x => x.RoleToRightsNavigations)
                .HasForeignKey(x => x.RoleId);
        }
    }
}
