using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class RightMap : IEntityTypeConfiguration<Right>
    {
        public void Configure(EntityTypeBuilder<Right> builder)
        {
            builder.ToTable("Right");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RightName);
            builder.Property(x => x.Type);
        }
    }
}
