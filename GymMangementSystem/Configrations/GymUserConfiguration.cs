using GymMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementSystem.Configrations
{
    public class GymUserConfigurations<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(u => u.Name)
         .HasColumnType("varchar(50)");
            builder.Property(u => u.Email)
         .HasColumnType("varchar(100)");
            builder.Property(u => u.Phone)
         .HasColumnType("varchar(11)");

            builder.ComplexProperty(u => u.Address);
            builder.HasIndex(u => u.Email)
          .IsUnique();
            builder.HasIndex(u => u.Phone)
          .IsUnique();

            builder.ToTable(X =>
            {
                X.HasCheckConstraint(
                    "ck_EmailConstraint",
                    "Email LIKE '%_@_%._%'"
                );

                X.HasCheckConstraint(
                    "ck_PhoneConstraint",
                    "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')"
                );
            });


        }
    }
}
