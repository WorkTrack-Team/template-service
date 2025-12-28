using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Template.Domain.Entities;
using Template.Infrastructure.Persistence.Converters;

namespace Template.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности TemplateVersion.
/// </summary>
public sealed class TemplateVersionConfiguration : IEntityTypeConfiguration<TemplateVersion>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TemplateVersion> builder)
    {
        Guard.Against.Null(builder);

        builder.ToTable("template_versions");

        builder.HasKey(tv => tv.Id);

        builder.Property(tv => tv.Id)
            .HasColumnName("id")
            .IsRequired();

        builder.Property(tv => tv.TemplateBundleId)
            .HasColumnName("template_bundle_id")
            .IsRequired();

        builder.Property(tv => tv.VersionNumber)
            .HasColumnName("version_number")
            .IsRequired()
            .HasConversion(new VersionNumberValueConverter());

        builder.Property(tv => tv.Content)
            .HasColumnName("content")
            .HasColumnType("jsonb")
            .IsRequired()
            .HasConversion(new JsonDocumentValueConverter());

        builder.Property(tv => tv.ContentHash)
            .HasColumnName("content_hash")
            .HasMaxLength(64)
            .IsRequired()
            .HasConversion(new ContentHashValueConverter());

        builder.Property(tv => tv.ContentSize)
            .HasColumnName("content_size")
            .IsRequired();

        builder.Property(tv => tv.Status)
            .HasColumnName("status")
            .HasMaxLength(20)
            .IsRequired()
            .HasConversion(new TemplateStatusValueConverter());

        builder.Property(tv => tv.StatusReason)
            .HasColumnName("status_reason")
            .HasMaxLength(500);

        builder.Property(tv => tv.SubmittedAt)
            .HasColumnName("submitted_at")
            .HasColumnType("timestamptz");

        builder.Property(tv => tv.SubmittedBy)
            .HasColumnName("submitted_by");

        builder.Property(tv => tv.SubmittedComment)
            .HasColumnName("submitted_comment")
            .HasMaxLength(1000);

        builder.Property(tv => tv.ReviewedAt)
            .HasColumnName("reviewed_at")
            .HasColumnType("timestamptz");

        builder.Property(tv => tv.ReviewedBy)
            .HasColumnName("reviewed_by");

        builder.Property(tv => tv.ReviewNotes)
            .HasColumnName("review_notes")
            .HasMaxLength(2000);

        builder.Property(tv => tv.Rating)
            .HasColumnName("rating");

        builder.Property(tv => tv.PublishedAt)
            .HasColumnName("published_at")
            .HasColumnType("timestamptz");

        builder.Property(tv => tv.PublishedBy)
            .HasColumnName("published_by");

        builder.Property(tv => tv.ReleaseNotes)
            .HasColumnName("release_notes")
            .HasMaxLength(2000);

        builder.Property(tv => tv.CreatedBy)
            .HasColumnName("created_by");

        builder.Property(tv => tv.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(tv => tv.UpdatedBy)
            .HasColumnName("updated_by");

        builder.Property(tv => tv.UpdatedAt)
            .HasColumnName("updated_at");

        // Индексы
        builder.HasIndex(tv => new { tv.TemplateBundleId, tv.VersionNumber })
            .IsUnique()
            .HasDatabaseName("uq_template_version");

        builder.HasIndex(tv => tv.Status)
            .HasDatabaseName("idx_template_versions_status");

        builder.HasIndex(tv => tv.ContentHash)
            .HasDatabaseName("idx_template_versions_content_hash");

        builder.HasIndex(tv => tv.PublishedAt)
            .HasDatabaseName("idx_template_versions_published_at");

        builder.HasIndex(tv => tv.CreatedAt)
            .HasDatabaseName("idx_template_versions_created_at");
    }
}
