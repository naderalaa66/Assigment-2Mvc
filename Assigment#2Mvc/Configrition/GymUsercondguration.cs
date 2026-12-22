using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assigment_2Mvc.Configrition
{
  public class GymUsercondguration:IEntityTypeConfiguration<Gymuser>
    {
        public void Configure(EntityTypeBuilder<Gymuser> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("Varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Phone)
            .HasColumnType("varchar")
            .HasMaxLength(11);

            builder.ComplexProperty(s => s.aaddress);

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("checkEmail", "Email Like'_%@_%._%'");
            });
            builder.Property(a => a.CreatedAt)
                .HasDefaultValueSql("(GETDATE())");


            builder.ToTable(
                x => {
                    x.HasCheckConstraint("phonecheck", "Phone LIKE '010%' OR Phone LIKE '012%' OR Phone LIKE '015%' OR Phone LIKE '011%'");

                });
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();
        }
    }
}
