using Microsoft.EntityFrameworkCore;
using Rent.Application.Interfaces.IRepository;
using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;

namespace Rent.Infrastructure.Persistence.Repositories
{
    public class AmenityRepository : IAmenityRepository
    {
        private readonly RentProDbContext _context;
        public AmenityRepository(RentProDbContext dbContext)
        {
            _context = dbContext;
        }

        public async Task<int> AddAmenity(int floorId, int amenityId)
        {
            FloorAmenity floorAmenity = new FloorAmenity();

            if (floorId != 0 && amenityId != 0)
            {
                floorAmenity.FloorId = floorId;
                floorAmenity.AmenityId = amenityId;

                var id = _context.FloorAmenities.Add(floorAmenity);
                await _context.SaveChangesAsync();
            }

            return floorAmenity.Id;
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

        public async Task<int> RemoveAmenity(int amenityId, int floorId)
        {
            var data = await _context.FloorAmenities.FirstOrDefaultAsync(x =>  x.AmenityId == amenityId && x.FloorId == floorId);

            if(data != null)
            {
                _context.FloorAmenities.Remove(data);
                await _context.SaveChangesAsync();
                return 1;
            }

            return 0;
        }
    }
}
