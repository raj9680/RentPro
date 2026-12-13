using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rent.Domain.Entities
{
    public class Bed
    {
        [Key]
        public int Id { get; set; }

        public int RoomId { get; set; }
        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.Beds))]
        public Room? Room { get; set; }

        public string? Name { get; set; }

        public int? RenterId { get; set; }
        [ForeignKey(nameof(RenterId))]
        [InverseProperty(nameof(User.Bed))]
        public User? User { get; set; }

        public DateTime? RentedOn { get; set; }


        // NVP
        [InverseProperty(nameof(Occupancy.Bed))]
        public ICollection<Occupancy> Occupancies { get; set; } = new List<Occupancy>(); 
    }
}
