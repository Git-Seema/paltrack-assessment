using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;
public class RecordConfiguration : IEntityTypeConfiguration<Record>
{
    public void Configure(EntityTypeBuilder<Record> b)
    {
        b.HasKey(x => x.Id);
        b.Property(x => x.Company).IsRequired().HasMaxLength(200);
        b.Property(x => x.ContactName).IsRequired().HasMaxLength(200);
        b.Property(x => x.Country).IsRequired().HasMaxLength(100);
        b.Property(x => x.OrderTotal).HasPrecision(18, 2);
    }
}
