using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Threading.RateLimiting;

namespace GymManagementSystem.Configurations
{
    public class GymUserConfigurations<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("nvarchar(50)");
            builder.Property(U => U.Email).HasColumnType("nvarchar(100)");
            builder.Property(U => U.Phone).HasColumnType("nvarchar(11)");
            builder.ComplexProperty(U => U.Address);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();

            builder.ToTable(X => 
            {
                X.HasCheckConstraint("ck_EmailConstraint", "Email LIKE '_%@_%._%'");
                X.HasCheckConstraint("ck_PhoneConstraint", "LEN(Phone) = 11 And Phone like ('010%') or  Phone like ('011%') or  Phone like ('012%')  or Phone like ('015%')");

        
            });





        }
    }
}
