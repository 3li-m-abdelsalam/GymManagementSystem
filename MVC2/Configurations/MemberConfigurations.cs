using GymManagementSystem.Entity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Configurations
{
    public class MemberConfigurations : GymUserConfigurations<Member> ,IEntityTypeConfiguration<Member>
    {
        public new void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Member> builder)
        {
            builder.Property(M=>M.CreatedAt).HasColumnName("Joindate").HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
