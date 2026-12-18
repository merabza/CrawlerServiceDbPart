using CrawlerServiceRoot.Domain.HostContentBlocks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrawlerServiceDbPart.Db.Configurations;

public sealed class HostContentBlockConfiguration : IEntityTypeConfiguration<HostContentBlock>
{
    public void Configure(EntityTypeBuilder<HostContentBlock> builder)
    {
        const string tableName = "HostContentBlocks";
        builder.ToTable(tableName);

        builder.HasKey(e => new { e.HostId, e.BlockHash });

        //ჰეში ტექსტიდან გამოითვლება, ბაზა მას არ აგენერირებს
        builder.Property(e => e.BlockHash).ValueGeneratedNever();

        builder.HasOne(d => d.HostNavigation).WithMany(p => p.HostContentBlocks).HasForeignKey(d => d.HostId);
    }
}
