using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;

namespace Rent.Application.Interfaces.IRepository
{
    public interface IOwnerRepository
    {
        Task<(IEnumerable<PropertyResponse> Properties, int TotalRecords)> ListAllPropertiesAsync(string propType, int page, int pageSize, int id);

        Task<(Property property, List<PriceHistory> rentalPriceHistory)>? SinglePropertyHierarchyAsync(int id, int page, int pageSize);

        Task<Property> AddProperty(Property property);

        Task<List<TenantsResponse>> ListAllTenantsAsync();
        Task<TenancyDetailResponse> TenantsDetailsAsync(int id);

        Task<int> AddFloorAsync(int id, Floor floor);

        Task<FloorAddResponse> ListFloorHierarchyResponse(int propId, int floorId);

        Task<int> AddFlatAsync(int floorId, Flat floor);

        Task<FlatAddResponse> FlatResponseAsync(int floorId, int flatId);

        Task<int> AddRoomAsync(int flatId, Room model);

        Task<RoomAddResponse> RoomAddResponseAsync(int flatId, int roomId);

        Task<int> BedAddAsync(int roomId, Bed model);

        Task<BedAddResponse> BedAddResponseAsync(int roomId, int bedId);
    }
}
