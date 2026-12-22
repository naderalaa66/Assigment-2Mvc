using Assigment_2Mvc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;

namespace Assigment_2Mvc.Configrition
{
    public class MemberConfigration:IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreatedAt)
                 .HasDefaultValueSql("(GETDATE())")
                 .HasColumnName("joinDate");
            

        }
    }
}
