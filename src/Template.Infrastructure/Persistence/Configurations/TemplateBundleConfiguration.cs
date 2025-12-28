using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Template.Domain.Entities;
using Template.Infrastructure.Persistence.Converters;

namespace Template.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности TemplateBundle.
/// </summary>
public sealed class TemplateBundleConfiguration : IEntityTypeConfiguration<TemplateBundle>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TemplateBundle> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("template_bundles");

        builder.HasKey(tb => tb.Id);

        builder.Property(tb => tb.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(tb => tb.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(tb => tb.Type)
            .HasColumnName("type")
            .HasMaxLength(50)
            .IsRequired()
            .HasConversion(new TemplateTypeValueConverter());

        builder.Property(tb => tb.Name)
            .HasColumnName("name")
            .HasMaxLength(255)
            .IsRequired()
            .HasConversion(new TemplateNameValueConverter());

        builder.Property(tb => tb.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(tb => tb.Metadata)
            .HasColumnName("metadata")
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb")
            .IsRequired()
            .HasConversion(new JsonDocumentValueConverter());

        builder.Property(tb => tb.Settings)
            .HasColumnName("settings")
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb")
            .IsRequired()
            .HasConversion(new JsonDocumentValueConverter());

        builder.Property(tb => tb.LatestVersion)
            .HasColumnName("latest_version")
            .IsRequired()
            .HasConversion(new VersionNumberValueConverter());

        builder.Property(tb => tb.PublishedVersion)
            .HasColumnName("published_version")
            .HasConversion(new VersionNumberNullableValueConverter());

        builder.Property(tb => tb.UsageCount)
            .HasColumnName("usage_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(tb => tb.AverageRating)
            .HasColumnName("average_rating")
            .HasColumnType("decimal(3,2)");

        builder.Property(tb => tb.LastUsedAt)
            .HasColumnName("last_used_at")
            .HasColumnType("timestamptz");

        builder.Property(tb => tb.CreatedBy)
            .HasColumnName("created_by");

        builder.Property(tb => tb.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(tb => tb.UpdatedBy)
            .HasColumnName("updated_by");

        builder.Property(tb => tb.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(tb => tb.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(tb => tb.DeletedAt)
            .HasColumnName("deleted_at")
            .HasColumnType("timestamptz");

        // Связь с версиями
        builder.HasMany(tb => tb.Versions)
            .WithOne()
            .HasForeignKey("TemplateBundleId")
            .OnDelete(DeleteBehavior.Cascade);

        // Индексы
        builder.HasIndex(tb => new { tb.TenantId, tb.Type })
            .HasDatabaseName("idx_template_bundles_tenant_type");

        builder.HasIndex(tb => tb.CreatedAt)
            .HasDatabaseName("idx_template_bundles_created_at");

        builder.HasIndex(tb => tb.UpdatedAt)
            .HasDatabaseName("idx_template_bundles_updated_at");

        builder.HasIndex(tb => tb.DeletedAt)
            .HasDatabaseName("idx_template_bundles_deleted_at");
    }
}
