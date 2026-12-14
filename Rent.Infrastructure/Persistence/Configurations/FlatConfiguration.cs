using Microsoft.EntityFrameworkCore;
using Rent.Domain.Entities;

namespace Rent.Infrastructure.Persistence.Configurations
{
    public static class FlatConfiguration
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flat>()
                .Property(x => x.Id)
                .UseIdentityColumn(seed: 800001, increment: 1);

            modelBuilder.Entity<Flat>()
                .Property(x => x.RegularRent)
                .HasPrecision(18, 2);
        }
    }
}
