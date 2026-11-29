using Microsoft.EntityFrameworkCore;
using Rent.Application.Interfaces.IRepository;
using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;

namespace Rent.Infrastructure.Persistence.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly RentProDbContext _dbContext;
        public OwnerRepository(RentProDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(IEnumerable<Property> Properties, int TotalRecords)> ListAllPropertiesAsync(string propType, int page, int pageSize, int id)
        {
            IQueryable<Property> query = _dbContext.Properties
                .AsNoTracking()
                .Where(x => x.OwnerId == id);

            int totalRecords = await query.CountAsync();

            var properties = await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            
            return (properties, totalRecords);
        }


        public async Task<Property>? ListPropertiesHierarchyAsync(int id, int page, int pageSize)
        {
            // page = Math.Max(page, 1);
            // pageSize = Math.Clamp(pageSize, 1, 100);

            var properties = await _dbContext.Properties
                .AsNoTracking()
                .AsSplitQuery()

                .Where(f => f.Id == id)
                .OrderBy(f => f.Id)
                .ThenBy(f => f.Id)

                .Skip((page - 1) * pageSize)
                .Take(pageSize)

                .Include(f => f.Floors)
                    .ThenInclude(fl => fl.Flats)
                        .ThenInclude(r => r.Rooms)
                            .ThenInclude(r => r.Beds)

                .FirstOrDefaultAsync();

            return properties;
        }


        public async Task<int> AddFloorAsync(int propId, Floor request)
        {
            bool propertyExists = await _dbContext.Properties.AnyAsync(x => x.Id == propId);

            if (!propertyExists)
                return 0;

            request.PropId = propId;
            await _dbContext.Floors.AddAsync(request);
            await _dbContext.SaveChangesAsync();

            return request.Id;
        }


        public async Task<FloorHierarchyResponse>? ListFloorHierarchyResponse(int propId, int floorId)
        {
            var data = await _dbContext.Floors
                        .Include(fl => fl.Flats)
                            .ThenInclude(f => f.Rooms)
                                .ThenInclude(r => r.Beds)
                        .FirstOrDefaultAsync(x => x.PropId == propId && x.Id == floorId);
            if (data == null)
                return new FloorHierarchyResponse();

            return new FloorHierarchyResponse
            {
                Id = data.Id,
                Name = data.Name,
                Type = "Floor",
                Capacity = 4,
                MonthlyRent = 2000,
                SecurityDeposit = 1500,
                Status = "Active",
                Flats = new()
            };
        }
    }
}
