using CrawlerServiceRoot.Domain.PseudoFolders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrawlerServiceDbPart.Db.Configurations;

public sealed class PseudoFolderConfiguration : IEntityTypeConfiguration<PseudoFolder>
{
    public void Configure(EntityTypeBuilder<PseudoFolder> builder)
    {
        const string tableName = "PseudoFolders";
        builder.ToTable(tableName);

        builder.HasKey(e => e.PfId);
        builder.HasIndex(e => new { e.FolderHashCode, e.HostId, e.SchemeId });

        builder.Property(e => e.FolderPath).HasMaxLength(PseudoFolderConstants.FolderPathLength);

        //SQL Server-ში თვითმიმართვადი კავშირი კასკადურად ვერ წაიშლება
        builder.HasOne(d => d.ParentPseudoFolderNavigation).WithMany(p => p.ChildPseudoFolders)
            .HasForeignKey(d => d.ParentPseudoFolderId).OnDelete(DeleteBehavior.ClientSetNull);
        builder.HasOne(d => d.SchemeNavigation).WithMany(p => p.PseudoFolders).HasForeignKey(d => d.SchemeId);
        builder.HasOne(d => d.HostNavigation).WithMany(p => p.PseudoFolders).HasForeignKey(d => d.HostId);
    }
}
