using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_mvc_.Configrations
{
    public class MemberShipConfigraion : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.HasOne(m => m.Plan).WithMany(p => p.PlanSubscriptions).HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
