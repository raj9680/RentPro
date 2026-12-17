using Microsoft.EntityFrameworkCore;
using Rent.Application.Interfaces.IRepository;
using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;
using Rent.Domain.Enums;

namespace Rent.Infrastructure.Persistence.Repositories
{
    public class OwnerRepository : IOwnerRepository
    {
        private readonly RentProDbContext _dbContext;
        public OwnerRepository(RentProDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(IEnumerable<PropertyResponse> Properties, int TotalRecords)> ListAllPropertiesAsync(string propType, int page, int pageSize, int id)
        {
            IQueryable<Property> query = _dbContext.Properties
                .Include(f => f.Floors)
                .ThenInclude(fl => fl.Flats)
                .ThenInclude(r => r.Rooms)
                .ThenInclude(b => b.Beds)
                .AsNoTracking()
                .Where(x => x.OwnerId == id);

            
            int totalRecords = await query.CountAsync();

            var properties = await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PropertyResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Address = p.Address,
                    City = p.City,

                    Capacity = p.Floors
                    .SelectMany(f => f.Flats)
                    .SelectMany(r => r.Rooms)
                    .SelectMany(b => b.Beds)
                    .Count(),

                    Occupied = _dbContext.RentalPriceHistory
                    .Where(x => x.Type == SpaceType.Bed && x.ExitedOn == null && _dbContext.Beds
                    .Any(b => b.Id == x.SpaceId && b.Room.Flat.Floor.PropId == p.Id))
                    .Select(x => x.SpaceId)
                    .Distinct()
                    .Count(),

                    Status = p.Status.ToString(),
                })
                .ToListAsync();
            
            return (properties, totalRecords);
        }


        public async Task<(Property property, List<RentalPriceHistory> rentalPriceHistory)> SinglePropertyHierarchyAsync(int id, int page, int pageSize)
        {
            var properties= await _dbContext.Properties
                .AsNoTracking()
                .AsSplitQuery()

                .Where(f => f.Id == id)
                .OrderBy(f => f.Id)

                .Include(f => f.Floors)
                    .ThenInclude(fa => fa.FloorAmenities)
                        .ThenInclude(a => a.Amenity)

                    .Include(p => p.Floors)
                        .ThenInclude(fl => fl.Flats)
                            .ThenInclude(f => f.Rooms)
                                .ThenInclude(b => b.Beds)
                .FirstOrDefaultAsync();

            var rentalHistory = await _dbContext.RentalPriceHistory
                .Where(x => x.Type == SpaceType.Bed && x.ExitedOn == null
                    && _dbContext.Beds.Any(b => b.Id == x.SpaceId && b.Room.Flat.Floor.PropId == id))
                .ToListAsync();


            return (properties, rentalHistory);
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


        public async Task<FloorAddResponse>? ListFloorHierarchyResponse(int propId, int floorId)
        {
            var data = await _dbContext.Floors
                        .Include(fl => fl.Flats)
                            .ThenInclude(f => f.Rooms)
                                .ThenInclude(r => r.Beds)
                        .FirstOrDefaultAsync(x => x.PropId == propId && x.Id == floorId);
            if (data == null)
                return new FloorAddResponse();

            return new FloorAddResponse
            {
                Id = data.Id,
                Name = data.Name,
                Type = "Floor",
                Capacity = 4,
                MonthlyRent = 2000,
                SecurityDeposit = 1500,
                Status = "Active"
            };
        }


        public async Task<int> AddFlatAsync(int floorId, Flat flat)
        {
            try
            {
                bool isFloor = await _dbContext.Floors
                    .AnyAsync(f => f.Id == floorId);

                if (!isFloor)
                    return 0;

                flat.FloorId = floorId;

                await _dbContext.Flats.AddAsync(flat);
                await _dbContext.SaveChangesAsync();
                return flat.Id;
            }
            catch (DbUpdateException ex)
            {
                return 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }


        public async Task<FlatAddResponse> FlatResponseAsync(int floorId, int flatId)
        {
            var data = await _dbContext.Flats.Where(fl => fl.Id == flatId && fl.FloorId == floorId).FirstOrDefaultAsync();

            if (data == null)
                return new FlatAddResponse();

            return new FlatAddResponse
            {
                Id = data.Id,
                Name = data.Name,
                Type = "Flat",
                Capacity = 8,
                MonthlyRent = 2200,
                SecurityDeposit = 2100,
                Status = "Active"
            };
        }


        public async Task<int> AddRoomAsync(int flatId, Room model)
        {
            bool data = await _dbContext.Flats.AnyAsync(x => x.Id == flatId);

            if (!data)
                return 0;

            try
            {
                model.FlatId = flatId;
                _dbContext.Rooms.Add(model);
                await _dbContext.SaveChangesAsync();

            } catch(DbUpdateException) {
                return 0;

            } catch (Exception) {
                return 0;
            }

            return model.Id;
        }


        public async Task<RoomAddResponse> RoomAddResponseAsync(int flatId, int roomId)
        {
            var data = await _dbContext.Rooms.Where(r => r.Id == roomId && r.FlatId == flatId).FirstOrDefaultAsync();

            if(data != null && data.Id == roomId)
            {
                return new RoomAddResponse
                {
                    Id = data.Id,
                    Name = data.Name,
                    Type = "Room",
                    Capacity = 8,
                    MonthlyRent = 2200,
                    SecurityDeposit = 2100,
                    Status = "Active"

                };
            }

            return new RoomAddResponse();
        }


        public async Task<int> BedAddAsync(int roomId, Bed model)
        {
            bool data = await _dbContext.Rooms.Where(r => r.Id == roomId).AnyAsync();

            if (!data)
                return 0;

            try
            {
                model.RoomId = roomId;
                _dbContext.Beds.Add(model);
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return 0;
            }
            catch (Exception)
            {
                return 0;
            }

            return model.Id;
        }


        public async Task<BedAddResponse> BedAddResponseAsync(int roomId, int bedId)
        {
            var data = await _dbContext.Beds.Where(b => b.RoomId == roomId && b.Id == bedId).FirstOrDefaultAsync();

            if (data == null || data.Id != bedId)
                return new BedAddResponse();

            return new BedAddResponse
            {
                Id = data.Id,
                Name = data.Name,
                Type = "Bed",
                Capacity = 1,
                RegularRent = data.RegularRent,
                SecurityDeposit = 2100,
                Status = "Active"
            };
        }

        public async Task<Property> AddProperty(Property property)
        {
            property.OwnerId = 100005;

            _dbContext.Properties.Add(property);

            await _dbContext.SaveChangesAsync();

            return property;
        }
    }
}
