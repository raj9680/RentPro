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

            var items = properties.Select(p => new PropertyResponse
            {
                Id = p.Id,
                Name = p.Name,
                Address = p.Address,
                City = p.City,
                EmptySpace = 5,
                Capacity = 20,
                Occupied = 12,
                Status = p.Status.ToString(),
            }).ToList();

            return new PropertySummaryResponse
            {
                Items = items,
                TotalPages = totalPages,
                TotalRecords = totalRecords,
                CurrentPage = page,
            };
        }

        // change
        public async Task<PropertyHierarchyResponse> ListPropertiesHierarchy(int id, int page, int pageSize)
        {
            var data = await _ownerRepository.ListPropertiesHierarchyAsync(id, page, pageSize);

            //PropertyHierarchyResponse result = PropertyHierarchyResponseExtention.ToPropertyHierarchy(data);

            #region Method 2 - Mapping

            PropertyHierarchyResponse result = new PropertyHierarchyResponse
            {
                Id = data.Id,
                Name = data.Name,
                Address = data.Address,
                Capacity = 40,
                Status = "Active",
                Floors = data.Floors.Select(f => new FloorResponse
                {
                    Id = f.Id,
                    Name = f.Name,
                    Type = "Floor",
                    Capacity = 8,
                    MonthlyRent = 4,
                    Status = "Active",
                    Flats = f.Flats.Select(fl => new FlatResponse
                    {
                        Id = fl.Id,
                        Name = fl.Name,
                        Type = "Flat",
                        Capacity = 10,
                        MonthlyRent = 2000,
                        Status = "Inactive",
                        Rooms = fl.Rooms.Select(r => new RoomResponse
                        {
                            Id = r.Id,
                            Name = r.Name,
                            Type = "Vacant",
                            Capacity = 2,
                            MonthlyRent = 5000,
                            Status = "Vacant",
                            Beds = r.Beds.Select(b => new BedResponse
                            {
                                Id = b.Id,
                                Name = b.Name,
                                Type = "Bed",
                                Capacity = 4,
                                MonthlyRent = 2500,
                                Status = "Active"
                            }).ToList()
                        }).ToList()
                    }).ToList()
                }).ToList()
            };

            #endregion

            return result;
        }


        public async Task<FloorAddResponse> AddFloorAsync(int propId, FloorAddRequest model)
        {
            Floor data = new Floor
            {
                Name = model.Name,
            };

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
            };

            int result = await _ownerRepository.BedAddAsync(roomId, bed);

            if (result == 0)
                return new BedAddResponse();

            return await _ownerRepository.BedAddResponseAsync(roomId, result);
        }
    }
}
