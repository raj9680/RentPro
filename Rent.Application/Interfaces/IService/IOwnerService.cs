using Rent.Contracts.DTOs.Owner;

namespace Rent.Application.Interfaces.IService
{
    public interface IOwnerService
    {
        Task<PropertySummaryResponse> ListProperties(string propType, int page, int pageSize, int claimId);

        Task<PropertyHierarchyResponse> SinglePropertyHierarchy(int id, int page, int pageSize);

        Task<PropertyAddResponse> AddPropertyAsync(PropertyAddRequest model);

        Task<List<TenantsResponse>> TenantsAsync();

        Task<TenancyDetailResponse> TenantDetails(int id);

        Task<FloorAddResponse> AddFloorAsync(int propId, FloorAddRequest model);

        Task<FlatAddResponse> AddFlatAsync(int floorId, FlatAddRequest model);

        Task<RoomAddResponse> AddRoomAsync(int flaId, RoomAddRequest model);

        Task<BedAddResponse> AddBedAsync(int roomId, BedAddRequest model);
    }
}
