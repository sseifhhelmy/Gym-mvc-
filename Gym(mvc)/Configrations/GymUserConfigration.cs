using Gym_mvc_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_mvc_.Configrations
{

    public class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(X => X.Phone).HasColumnType("varchar").HasMaxLength(11);

            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();


            builder.ToTable(t => {
                t.HasCheckConstraint("GymUser_EmailCheck", "Email Like  '_%@_%._%' ");
                t.HasCheckConstraint("GymUser_PhoneCheck", "LEN(Phone) = 11 AND Phone NOT LIKE '%[^0-9]%' AND LEFT(Phone, 3) IN ('010', '011', '012', '015')");

            });

        }
    }
}
