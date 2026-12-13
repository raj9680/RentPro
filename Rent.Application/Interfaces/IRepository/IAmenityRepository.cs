using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;

namespace Rent.Application.Interfaces.IRepository
{
    public interface IAmenityRepository
    {
        Task<List<AmenityResponse>> GetAllAmenityAsync(int propId, int floorId);
        Task<int> AddAmenity(int floorId, int amenityId);
        Task<int> RemoveAmenity(int amenityId, int floorId);
    }
}
