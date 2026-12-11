using Microsoft.EntityFrameworkCore;
using Rent.Application.Interfaces.IRepository;
using Rent.Contracts.DTOs.Owner;

namespace Rent.Infrastructure.Persistence.Repositories
{
    public class AmenityRepository : IAmenityRepository
    {
        private readonly RentProDbContext _context;
        public AmenityRepository(RentProDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<List<AmenityResponse>> GetAllAmenityAsync(int propId, int floorId)
        {
            if (propId == 0 && floorId == 0) 
            { 
                // return all Amenities
                return await _context.Amenities
                .AsNoTracking()
                .Select(a => new AmenityResponse
                {
                    Id = a.Id,
                    Name = a.Name
                })
            .ToListAsync();
            }

            else if (floorId != 0)
            {
                // return Floor & Property specific Amenities
                return await _context.Amenities
                     .AsNoTracking()
                     .Select(a => new AmenityResponse
                     {
                         Id = a.Id,
                         Name = a.Name,
                         IsAssigned = a.FloorAmenities.Any(fa => fa.FloorId == floorId)
                     }).ToListAsync();
            }

            // return Peroperty specific Amenities
            return await _context.Amenities
                .AsNoTracking()
                .Select(a => new AmenityResponse
            {
                Id = a.Id,
                Name = a.Name,
                IsAssigned = a.FloorAmenities.Any(fa => fa.Floor.PropId == propId)
            })
            .ToListAsync();
        }
    }
}
