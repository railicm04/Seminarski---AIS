using DigitalMarketingAgency.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalMarketingAgency.DAL.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(50);
        builder.Property(i => i.Amount).HasPrecision(18, 2);
        builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(i => i.IssueDate).HasColumnType("date");
        builder.Property(i => i.DueDate).HasColumnType("date");
        builder.HasIndex(i => i.InvoiceNumber).IsUnique();

        builder.HasOne(i => i.Campaign)
            .WithMany(p => p.Invoices)
            .HasForeignKey(i => i.CampaignId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
