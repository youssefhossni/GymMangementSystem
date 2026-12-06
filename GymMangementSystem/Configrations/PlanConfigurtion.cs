using GymMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementSystem.Configrations
{
    public class PlanConfigurtion : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(M => M.CreatedAt)
                  .HasDefaultValueSql("GETDATE()");
            builder.ToTable(X =>
            {
                X.HasCheckConstraint("ck_DurationDaysConstraint", "DurationDays Between 1 And 365");



            });
        }
    }
}
