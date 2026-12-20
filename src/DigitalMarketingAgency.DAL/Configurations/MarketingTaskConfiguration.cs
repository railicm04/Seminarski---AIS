using DigitalMarketingAgency.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketingAgency.DAL.Configurations;

public class MarketingTaskConfiguration : IEntityTypeConfiguration<MarketingTask>
{
    public void Configure(EntityTypeBuilder<MarketingTask> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(2000);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.DueDate).HasColumnType("date");

        // Tasks are removed together with their campaign.
        builder.HasOne(t => t.Campaign)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.AssignedSpecialist)
            .WithMany(d => d.Tasks)
            .HasForeignKey(t => t.AssignedSpecialistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
