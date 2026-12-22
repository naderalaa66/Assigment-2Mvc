using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assigment_2Mvc.Configrition
{
    public  class  TrainerConfirtion :IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("(GETDATE())");

            builder.Property(x=>x.CreatedAt)
            .HasDefaultValueSql("(GETDATE())");

            //base.Configure(builder);
            builder.Property(x => x.speciality)
                .IsRequired();

            builder.HasMany(x => x.Sessionconnect)
                .WithOne(s => s.trainer)
                .HasForeignKey(f => f.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
