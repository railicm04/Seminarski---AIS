using DigitalMarketingAgency.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketingAgency.DAL.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ToTable("Campaigns");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.Budget).HasPrecision(18, 2);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.StartDate).HasColumnType("date");
        builder.Property(p => p.Deadline).HasColumnType("date");

        builder.HasOne(p => p.Client)
            .WithMany(c => c.Campaigns)
            .HasForeignKey(p => p.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Specialist)
            .WithMany(d => d.Campaigns)
            .HasForeignKey(p => p.SpecialistId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Service)
            .WithMany(s => s.Campaigns)
            .HasForeignKey(p => p.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
