using System.ComponentModel.DataAnnotations.Schema;

namespace Rent.Domain.Entities
{
    public class InvoiceHistory
    {
        public int Id { get; set; }
        
        public int PriceHistoryId { get; set; }
        [ForeignKey(nameof(PriceHistoryId))]
        [InverseProperty(nameof(PriceHistory.InvoiceHistories))]
        public PriceHistory? PriceHistory { get; set; }
        
        public string? InvoiceName { get; set; }
        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Paid { get; set; }
        public bool Status { get; set; }
    }
}
