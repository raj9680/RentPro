using Microsoft.EntityFrameworkCore;
using Rent.Domain.Entities;

namespace Rent.Infrastructure.Persistence.Configurations
{
    public static class InvoiceHistoryConfiguration
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceHistory>()
                .Property(x => x.Id)
                .UseIdentityColumn(seed: 800001, increment: 2);

            modelBuilder.Entity<InvoiceHistory>()
                .ToTable(t => t.HasCheckConstraint("CK_InvoiceHistory_Period", 
                "[PeriodEnd] >= [PeriodStart] AND DATEDIFF(day, [PeriodStart], [PeriodEnd]) <= 31"));
        }
    }
}
