using Rent.Application.Extensions;
using Rent.Application.Interfaces.IRepository;
using Rent.Application.Interfaces.IService;
using Rent.Contracts.DTOs.Owner;
using Rent.Domain.Entities;

namespace Rent.Application.Services
{
    public class OwnerService : IOwnerService
    {
        private readonly IOwnerRepository _ownerRepository;
        public OwnerService(IOwnerRepository ownerRepository)
        {
            _ownerRepository = ownerRepository;
        }

        public async Task<PropertySummaryResponse> ListProperties(string propType, int page, int pageSize, int id)
        {
            var (properties, totalRecords) = await _ownerRepository.ListAllPropertiesAsync(propType, page, pageSize, id);

            int totalPages = (int)Math.Ceiling(((double)totalRecords/pageSize));

            var items = properties.ToList();

            return new PropertySummaryResponse
            {
                Items = items,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                CurrentPage = page,
            };
        }

        // change
        public async Task<PropertyHierarchyResponse> SinglePropertyHierarchy(int id, int page, int pageSize)
        {
            var (data, rentalHistory) = await _ownerRepository.SinglePropertyHierarchyAsync(id, page, pageSize);

            var beds = data.Floors.Where(f => f.PropId == id)
                .SelectMany(f => f.Flats)
                .SelectMany(f => f.Rooms)
                .SelectMany(r => r.Beds);

            var flats = data.Floors.Where(f => f.PropId == id)
                .SelectMany(f => f.Flats);

            int capacity = beds.Count();

            //PropertyHierarchyResponse result = PropertyHierarchyResponseExtention.ToPropertyHierarchy(data);

            #region Method 2 - Mapping

            PropertyHierarchyResponse result = new PropertyHierarchyResponse
            {
                Id = data.Id,
                Name = data.Name,
                Address = data.Address,

                EmptySpaces = capacity - rentalHistory.Count(),
                PeopleStaying = rentalHistory.Count(),
                Capacity = capacity,

                Status = "Active",

                Floors = data.Floors.Select(f => new FloorResponse
                {
                    Id = f.Id,
                    Name = f.Name,
                    Type = "Floor",
                    Capacity = f.Flats
                        .SelectMany(fl => fl.Rooms)
                        .SelectMany(r => r.Beds)
                        .Count(),

                    MonthlyRent = 4,
                    Status = "Active",

                    Amenities = f.FloorAmenities.Select(fa => new AmenityResponse
                    {
                        Id = fa.Amenity.Id,
                        Name = fa.Amenity.Name
                    }).ToList(),

                    Flats = f.Flats.Select(fl => new FlatResponse
                    {
                        Id = fl.Id,
                        Name = fl.Name,
                        Type = "Flat",
                        Capacity = fl.Rooms
                            .SelectMany(r => r.Beds)
                            .Count(),

                        MonthlyRent = 2000,
                        Status = "Active",

                        Rooms = fl.Rooms.Select(r => new RoomResponse
                        {
                            Id = r.Id,
                            Name = r.Name,
                            Type = "Room",
                            Capacity = r.Beds.Count(),

                            MonthlyRent = 5000,
                            Status = rentalHistory.Any(x => x.ExitedOn == null && r.Beds.Any(b => b.Id == x.SpaceId)),

                            Beds = r.Beds.Select(b => new BedResponse
                            {
                                Id = b.Id,
                                Name = b.Name,
                                Type = "Bed",
                                Capacity = 1,
                                RegularRent = b.RegularRent,
                                Rented = rentalHistory.Any(x => x.SpaceId == b.Id),
                                RentedDate = DateTime.Now,
                                Status = "Active"

                            }).ToList()

                        }).ToList()

                    }).ToList()

                }).ToList()
            };

            #endregion

            return result;
        }


        public async Task<PropertyAddResponse> AddPropertyAsync(PropertyAddRequest model)
        {
            Property property = PropertyAddExtension.ToProperty(model);

            property = await _ownerRepository.AddProperty(property);

            return new PropertyAddResponse
            {
                Id = property.Id,
                Name = property.Name
            };
        }

        public async Task<FloorAddResponse> AddFloorAsync(int propId, FloorAddRequest model)
        {
            Floor data = new Floor
            {
                Name = model.Name,
                FloorAmenities = new List<FloorAmenity>()
            };
            
            foreach(int amenityId in model.AmenityIds ?? new List<int>())
            {
                data.FloorAmenities.Add(new FloorAmenity
                {
                    AmenityId = amenityId
                });
            }

            int result = await _ownerRepository.AddFloorAsync(propId, data);

            if (result == 0)
                return new FloorAddResponse();

            return await _ownerRepository.ListFloorHierarchyResponse(propId, result);
        }

        public async Task<FlatAddResponse> AddFlatAsync(int floorId, FlatAddRequest model)
        {
            Flat data = new Flat
            {
                Name = model.Name,
            };

            int result = await _ownerRepository.AddFlatAsync(floorId, data);

            if (result == 0)
                return new FlatAddResponse();

            return await _ownerRepository.FlatResponseAsync(floorId, result);
        }

        public async Task<RoomAddResponse> AddRoomAsync(int flaId, RoomAddRequest model)
        {
            Room room = new Room
            {
                Name = model.Name
            };

            int result = await _ownerRepository.AddRoomAsync(flaId, room);

            if (result == 0)
                return new RoomAddResponse();

            return await _ownerRepository.RoomAddResponseAsync(flaId, result);
        }

        public async Task<BedAddResponse> AddBedAsync(int roomId, BedAddRequest model)
        {
            Bed bed = new Bed
            {
                Name = model.Name,
                RegularRent = model.RegularRent
            };

            int result = await _ownerRepository.BedAddAsync(roomId, bed);

            if (result == 0)
                return new BedAddResponse();

            return await _ownerRepository.BedAddResponseAsync(roomId, result);
        }

        public async Task<List<TenantsResponse>> TenantsAsync()
        {
            var data = await _ownerRepository.ListAllTenantsAsync();

            return data;
        }

        public async Task<TenancyDetailResponse> TenantDetails(int id)
        {
            var data = await _ownerRepository.TenantsDetailsAsync(id);

            return data;
        }
    }
}
