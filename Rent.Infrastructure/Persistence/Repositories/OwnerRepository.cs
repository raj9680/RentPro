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

                    Occupied = _dbContext.PriceHistory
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

        public async Task<(Property property, List<PriceHistory> rentalPriceHistory)> SinglePropertyHierarchyAsync(int id, int page, int pageSize)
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

            var rentalHistory = await _dbContext.PriceHistory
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

        public async Task<List<TenantsResponse>> ListAllTenantsAsync()
        {
            var data = await _dbContext.PriceHistory.Select(p => new TenantsResponse
            {
                Id = p.Id,
                Name = _dbContext.UserIdentifications.Where(u => u.UserId == p.RenterId).Select(u => u.FullName).FirstOrDefault(),

                PropertyName = _dbContext.Properties
                                .Where(pp => pp.Floors
                                    .Any(fl => fl.Flats
                                        .Any(f => f.Rooms
                                            .Any(r => r.Beds
                                                .Any(b => b.Id == p.SpaceId)))))
                                .Select(pp => pp.Name)
                                .FirstOrDefault(),

               RentedAs = p.Type.ToString(),
               MoveIn = p.RentedOn,
               ExitedOn = p.ExitedOn.ToString(),
               PeopleStaying = 0,
               Status = "",
               PaymentMade = ""
            }).ToListAsync();

            return data;
        }

        public async Task<TenancyDetailResponse?> TenantsDetailsAsync(int id)
        {
            var tenancy = await _dbContext.PriceHistory
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (tenancy == null) return null;

            var renter = await _dbContext.UserIdentifications
                .AsNoTracking()
                .Where(u => u.UserId == tenancy.RenterId)
                .Select(u => new { u.FullName, u.PhoneNumber })
                .FirstOrDefaultAsync();

            var email = await _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == tenancy.RenterId)
                .Select(u => u.Email)
                .FirstOrDefaultAsync();

            var bed = await _dbContext.Beds
                .AsNoTracking()
                .Where(b => b.Id == tenancy.SpaceId)
                .Select(b => new
                {
                    BedName = b.Name,
                    RoomName = b.Room!.Name,
                    FlatName = b.Room.Flat!.Name,
                    FloorName = b.Room.Flat.Floor!.Name,
                    PropertyName = b.Room.Flat.Floor.Property!.Name,
                    Address = b.Room.Flat.Floor.Property.Address,
                    BedPrice = b.RegularRent
                })
                .FirstOrDefaultAsync();

            var people = await _dbContext.PriceHistory
                .AsNoTracking()
                .Where(h => h.SpaceId == tenancy.SpaceId)
                .Select(h => new PeopleStaying
                {
                    Name = _dbContext.UserIdentifications.Where(u => u.UserId == h.RenterId).Select(u => u.FullName).FirstOrDefault() ?? "",
                    Phone = _dbContext.UserIdentifications.Where(u => u.UserId == h.RenterId).Select(u => u.PhoneNumber).FirstOrDefault() ?? "",
                    Relation = h.RenterId == tenancy.RenterId ? "Self" : "Co-tenant",
                    Role = h.RenterId == tenancy.RenterId ? "Primary Tenant" : "Tenant"
                })
                .ToListAsync();

            var invoiceHistory = await _dbContext.InvoiceHistory.AsNoTracking().Where(i => i.PriceHistoryId == tenancy.Id).Select(ii => new InvoiceHistory
            {
                InvoiceName = ii.InvoiceName,
                PeriodStart = ii.PeriodStart,
                PeriodEnd = ii.PeriodEnd,
                Amount = bed.BedPrice,
                Paid = ii.Paid,
                Status = ii.Status
            }).ToListAsync();

            return new TenancyDetailResponse
            {
                RentorName = renter?.FullName ?? "",
                RentorPhone = renter?.PhoneNumber ?? "",
                RentorEmail = email ?? "",
                MoveIn = tenancy.RentedOn,

                SpaceName = bed == null ? null : new SpaceName
                {
                    PropertyName = bed.PropertyName,
                    FloorName = bed.FloorName,
                    FlatName = bed.FlatName,
                    RoomName = bed.RoomName,
                    BedName = bed.BedName
                },

                Overview = new Overview
                {
                    Space = bed?.BedName ?? "",
                    Location = bed?.Address ?? "",
                    BillsDueOn = null,
                    MonthlyRent = bed?.BedPrice,
                    Notice = "NA",
                    PeopleStaying = people,
                    SecurityDeposit = "NA",
                    PaymentPeriod = invoiceHistory.Where(x => x.Paid == 0).OrderBy(x => x.PeriodStart).Select(x => new PaymentPeriod
                    {
                        StartDate = x.PeriodStart,
                        EndDate = x.PeriodEnd
                    }).FirstOrDefault()
                },

                Bills = invoiceHistory.Select(b => new Bills
                {
                    InvoiceName = b.InvoiceName,
                    Period = b.PeriodStart.ToString("dd MMM") + " - " + b.PeriodEnd.ToString("dd MMM yyyy"),
                    DueDate = DateOnly.FromDateTime(b.PeriodEnd.AddDays(1)),
                    Amount = b.Amount,
                    Paid = b.Paid,
                    Status = b.Status
                }).ToList()
            };
        }
    }
}
