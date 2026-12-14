using Microsoft.EntityFrameworkCore;
using Rent.Domain.Entities;

namespace Rent.Infrastructure.Persistence.Configurations
{
    public static class RentalPriceHistoryConfiguration
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RentalPriceHistory>()
                .Property(x => x.RentalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<RentalPriceHistory>()
                .Property(x => x.AgreedRent)
                .HasPrecision(18, 2);
        }
    }
}
