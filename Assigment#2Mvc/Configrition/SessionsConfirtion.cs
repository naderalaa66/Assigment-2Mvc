using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assigment_2Mvc.Configrition
{
    public class SessionsConfirtion : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("checkCapacity", "Capacity between 1 and 25 ");
                x.HasCheckConstraint("checkDate", "EndDate > StartDate");
            });

        }
    }
}
