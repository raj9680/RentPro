using Rent.Application.Interfaces.IRepository;
using Rent.Application.Interfaces.IService;
using Rent.Contracts.DTOs.Owner;

namespace Rent.Application.Services
{
    public class AmenityService : IAmenityService
    {
        private readonly IAmenityRepository _amenityRepository;
        public AmenityService(IAmenityRepository amenityRepository)
        {
            _amenityRepository = amenityRepository;
        }

        public async Task<List<AmenityResponse>> ListAmenities(int propId, int floorId)
        {
            return await _amenityRepository.GetAllAmenityAsync(propId, floorId);
        }

        public async Task<int> AddAmenityAsync(int floorId, int amenityId)
        {
            int result = 0;
            if (floorId > 0 && amenityId != 0)
            {
                result = await _amenityRepository.AddAmenity(floorId, amenityId);
            }

            if (result > 0)
                return result;

            return 0;
        }

        public async Task<int> RemoveAmenityAsync(int amenityId, int floorId)
        {
            return await _amenityRepository.RemoveAmenity(amenityId, floorId);
        }
    }
}
