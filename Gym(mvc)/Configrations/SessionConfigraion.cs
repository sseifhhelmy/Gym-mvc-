using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym_mvc_.Configrations
{
    public class SessionConfigraion : IEntityTypeConfiguration<Session>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.HasOne(x => x.Trainer).WithMany(t => t.Sessions).OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SesseionCapacityConstraint", "Capacity Between 1 and 25 ");
                t.HasCheckConstraint("SesseionEndDateAfterStartDate", "EndDate > StartDate ");
            });
        }
    }
}
