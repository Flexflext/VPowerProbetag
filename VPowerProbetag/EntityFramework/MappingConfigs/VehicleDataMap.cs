using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.Validation;

namespace VPowerProbetag.EntityFramework.MappingConfigs
{
    public class VehicleDataMap : IEntityTypeConfiguration<VehicleData>
    {
        public void Configure(EntityTypeBuilder<VehicleData> builder)
        {
            builder.ToTable("VehicleData");
            builder.HasKey(x => x.Id);
            builder.Property(v => v.Owner).IsRequired().HasMaxLength(VehicleLimits.Owner);
            builder.Property(v => v.Vin).IsRequired().HasMaxLength(VehicleLimits.Vin);
            builder.Property(v => v.LicensePlate).IsRequired().HasMaxLength(VehicleLimits.LicensePlate);
            builder.Property(v => v.Manufacturer).IsRequired().HasMaxLength(VehicleLimits.Manufacturer);
            builder.Property(v => v.Model).HasMaxLength(VehicleLimits.Model);
            builder.Property(v => v.TypeDesignation).HasMaxLength(VehicleLimits.TypeDesignation);
            builder.Property(v => v.ManufacturerCode).HasMaxLength(VehicleLimits.ManufacturerCode);
            builder.Property(v => v.TypeCode).HasMaxLength(VehicleLimits.TypeCode);
            builder.HasIndex(v => v.Vin).IsUnique();
        }
    }
}
