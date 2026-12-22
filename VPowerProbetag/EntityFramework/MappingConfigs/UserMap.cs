using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Validation;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class UserMap : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Login).IsRequired().HasMaxLength(AccountLimits.Login);
            builder.HasIndex(x => x.Login).IsUnique();
        }
    }
}
