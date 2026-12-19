using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_mvc_.Configrations
{
    public class PlanConfigration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("PlanDurationCheck", "DurationInDays between 1 and 365");
            });
        }
    }
}
