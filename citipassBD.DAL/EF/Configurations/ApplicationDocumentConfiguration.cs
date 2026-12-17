using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class ApplicationDocumentConfiguration : IEntityTypeConfiguration<ApplicationDocument>
    {
        public void Configure(EntityTypeBuilder<ApplicationDocument> builder)
        {
            builder.ToTable("ApplicationDocuments", "Registration");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DocumentType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.FileName).HasMaxLength(255).IsRequired();
            builder.Property(x => x.StorageKey).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.ContentType).HasMaxLength(150);
            builder.Property(x => x.FileHash).HasMaxLength(256);
            builder.Property(x => x.UploadedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Application)
                .WithMany(a => a.Documents)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.UploadedByUser)
                .WithMany(u => u.UploadedDocuments)
                .HasForeignKey(x => x.UploadedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.ApplicationId);
            builder.HasIndex(x => x.UploadedBy);
        }
    }
}

