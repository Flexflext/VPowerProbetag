using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class VehicleDataMap : IEntityTypeConfiguration<VehicleData>
    {
        public void Configure(EntityTypeBuilder<VehicleData> builder)
        {
            builder.ToTable("VehicleData");
            builder.HasKey(x => x.Id);
            builder.Property(v => v.Owner).IsRequired().HasMaxLength(200);
            builder.Property(v => v.Vin).IsRequired().HasMaxLength(17);
            builder.Property(v => v.LicensePlate).IsRequired().HasMaxLength(15);
            builder.Property(v => v.Manufacturer).IsRequired().HasMaxLength(100);
            builder.Property(v => v.Model).HasMaxLength(100);
            builder.Property(v => v.TypeDesignation).HasMaxLength(100);
            builder.Property(v => v.ManufacturerCode).HasMaxLength(4);
            builder.Property(v => v.TypeCode).HasMaxLength(10);
            builder.HasIndex(v => v.Vin).IsUnique();
        }
    }
}
