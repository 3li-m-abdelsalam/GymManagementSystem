using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(X => X.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(X =>
            {
                X.HasCheckConstraint("Ck_CapacityConstraints", "Capacity Between 1 and 25");
                X.HasCheckConstraint("Ck_StartEndDateConstraints", "EndDate > StartDate");
            });

            builder.HasOne(x => x.Trainers)
                   .WithMany(T => T.Sessions)
                   .HasForeignKey(x => x.trainerId)
                   .OnDelete(DeleteBehavior.Restrict);

        }


    }
}
