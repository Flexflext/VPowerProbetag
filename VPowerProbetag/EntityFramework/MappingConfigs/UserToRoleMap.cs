using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class UserToRoleMap : IEntityTypeConfiguration<UserToRole>
    {
        public void Configure(EntityTypeBuilder<UserToRole> builder)
        {
            builder.ToTable("UserToRole");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RoleId);
            builder.Property(x => x.UserId);

            builder.HasOne(x => x.UserNavigation)
                .WithMany(x => x.UserToRoleNavigations)
                .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.RoleNavigation)
                .WithMany(x => x.UserToRoleNavigations)
                .HasForeignKey(x => x.RoleId);
        }
    }
}
