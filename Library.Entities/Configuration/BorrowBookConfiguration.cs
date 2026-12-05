using Library.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Entities.Configuration
{
    public class BorrowBookConfiguration
        : IEntityTypeConfiguration<BorrowBook>
    {
        public void Configure(EntityTypeBuilder<BorrowBook> builder)
        {
            builder.HasKey(entity => entity.Id);

            builder.HasOne(entity => entity.Book)
                .WithMany()
                .HasForeignKey(entity => entity.BookId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(entity => entity.User)
                .WithMany()
                .HasForeignKey(entity => entity.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}