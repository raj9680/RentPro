using Rent.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rent.Domain.Entities
{
    public class PriceHistory
    {
        public int Id { get; set; }
        public SpaceType Type { get; set; }
        public int SpaceId { get; set; } // can store FlatId, BedId & RoomId

        public int RenterId { get; set; }
        [ForeignKey(nameof(RenterId))]
        [InverseProperty(nameof(User.Renter))]
        public User? User { get; set; }

        public decimal RentalPrice { get; set; }
        public decimal AgreedRent { get; set; }
        public DateTime? RentedOn { get; set; }
        public DateTime? ApplicableOn { get; set; }
        public DateTime? ExitedOn { get; set; }

        // NVP
        [InverseProperty(nameof(InvoiceHistory.PriceHistory))]
        public ICollection<InvoiceHistory>? InvoiceHistories { get; set; }
    }
}
