using Rent.Contracts.DTOs.Owner;

namespace Rent.Application.Interfaces.IService
{
    public interface IAmenityService
    {
        Task<List<AmenityResponse>> ListAmenities(int propId, int floorId);
        Task<int> AddAmenityAsync(int floorId, int amenityId);
        Task<int> RemoveAmenityAsync(int amenityId, int floorId);
    }
}
