using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assigment_2Mvc.Configrition
{
    public class MembershipConfigurations : IEntityTypeConfiguration<Reletionshipplaingmemberf>
    {
        public void Configure(EntityTypeBuilder<Reletionshipplaingmemberf> builder)
        {

            builder.Property(x => x.EndDate)
                   .HasDefaultValueSql("(GETDATE())");



        }
    }
}
