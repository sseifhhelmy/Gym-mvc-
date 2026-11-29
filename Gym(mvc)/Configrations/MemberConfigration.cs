using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_mvc_.Configrations
{
    public class MemberConfigration:GymUserConfigration<Members>,IEntityTypeConfiguration<Members>
    {

        public new void Configure(EntityTypeBuilder<Members> builder)
        {
            builder.Property(x => x.CreatedAt).HasColumnName("JoinDate").HasDefaultValueSql("GetDate()");
            base .Configure(builder);
        }
    }
}
