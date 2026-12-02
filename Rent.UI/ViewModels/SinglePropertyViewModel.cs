using Rent.Contracts.DTOs.Owner;

namespace Rent.UI.ViewModels
{
    public class SinglePropertyViewModel
    {
        public PropertyHierarchyResponse? Property { get; set; }
        public List<FloorResponse>? ListFloors { get; set; }
        public FloorAddRequest? AddFloor { get; set; } = new();
        public FlatAddRequest? AddFlat { get; set; } = new();
        public RoomAddRequest? AddRoom { get; set; } = new();
        public BedAddRequest? AddBed { get; set; } = new();
    }
}
