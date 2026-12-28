
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectSetup.Shared.Modules.FileManagement.Domain.Models;

namespace ProjectSetup.Shared.Modules.FileManagement.Data.DatabaseContext
{
    public class FileMetadataConfiguration
        : IEntityTypeConfiguration<FileMetadata>
    {
        public void Configure(EntityTypeBuilder<FileMetadata> b)
        {
            b.ToTable("filemanagement_files");

            b.HasKey(e => e.Id);

            b.Property(e => e.OriginalFileName)
                .HasMaxLength(255)
                .IsRequired();

            b.Property(e => e.StorageKey)
                .HasMaxLength(260)
                .IsRequired();

            b.HasIndex(e => e.StorageKey)
                .IsUnique();

            b.Property(e => e.ContentType)
                .HasMaxLength(255)
                .IsRequired();

            b.Property(e => e.Size)
                .IsRequired();
        }
    }

    public class FileAssociationConfiguration
        : IEntityTypeConfiguration<FileAssociation>
    {
        public void Configure(EntityTypeBuilder<FileAssociation> b)
        {
            b.ToTable("filemanagement_associations");

            b.HasKey(e => e.Id);

            b.Property(e => e.EntityType)
                .HasMaxLength(100)
                .IsRequired();

            b.HasIndex(e => new
            {
                e.FileMetadataId,
                e.EntityType,
                e.EntityId
            }).IsUnique();

            b.HasIndex(e => new
            {
                e.EntityType,
                e.EntityId
            });

            b.HasOne(e => e.FileMetadata)
                .WithMany(e => e.Associations)
                .HasForeignKey(e => e.FileMetadataId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
