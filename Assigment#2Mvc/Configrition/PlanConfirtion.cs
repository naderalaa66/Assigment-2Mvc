using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assigment_2Mvc.Configrition
{
    public class PlanConfirtion : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.createdDate)
                .HasDefaultValueSql("(GETDATE())");
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("checkDurationDays", "DurationDays between 1 and 365");
            });
                
        }
    }
}
