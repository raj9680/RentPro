using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rent.API.Common;
using Rent.Application.Interfaces.IService;
using Rent.Contracts.DTOs.Auth;
using Rent.Contracts.DTOs.Owner;
using System.Security.Claims;

namespace Rent.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OwnerController : ControllerBase
    {
        private readonly IOwnerService _ownerService;
        public OwnerController(IOwnerService ownerService)
        {
            _ownerService = ownerService;
        }


        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult> Property(string? propType, int page = 1, [FromQuery] int pageSize = 4)
        {
            Claim? idClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (idClaim == null)
                return Unauthorized(new ApiResponse<LoginResponse>
                {
                     Success = false,
                     Message = "Session Expired. Login again!"
                });

            var data = await _ownerService.ListProperties(propType, page, pageSize, Convert.ToInt32(idClaim.Value));

            return Ok(new ApiResponse<PropertySummaryResponse>
            {
                Success = true,
                Data = data,
                Message = "NA",
                Errors = []
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetPropertyHierarchy(int id, int page = 1, int pageSize = 2)
        {
            var data = await _ownerService.SinglePropertyHierarchy(id, page, pageSize);

            if(data != null)
            {
                return Ok(new ApiResponse<PropertyHierarchyResponse>
                {
                    Success = true,
                    Data = data,
                    Message = "NA",
                    Errors = []
                });
            }

            return BadRequest(new ApiResponse<PropertyHierarchyResponse>
            {
                Success = false,
                Data = new(),
                Message = "Nothing found",
                Errors = []
            });
        }


        [HttpGet]
        [Authorize(Roles ="Owner")]
        public async Task<ActionResult> AllTenants()
        {
            var data = await _ownerService.TenantsAsync();

            return Ok(new ApiResponse<List<TenantsResponse>>
            {
                Success = true,
                Data = data,
                Message = "",
                Errors = []
            });
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult> TenantDetail(int id)
        {
            var data = await _ownerService.TenantDetails(id);
            return Ok(new ApiResponse<TenancyDetailResponse>
            {
                Success = true,
                Data = data,
                Message = "NA",
                Errors = []
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<PropertyAddResponse>>> AddProperty(PropertyAddRequest property)
        {
            var data = await _ownerService.AddPropertyAsync(property);

            return Ok(new ApiResponse<PropertyAddResponse>
            {
                Success = true,
                Data = data,
                Message = "Property added successfully!",
                Errors = []
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpPost("{id:int}")]
        public async Task<ActionResult> AddFloor(int id, FloorAddRequest model)
        {
            var data = await _ownerService.AddFloorAsync(id, model);

            if(data != null && data.Id > 0)
            {
                return Ok(new ApiResponse<FloorAddResponse>
                {
                    Success = true,
                    Data = data,
                    Message = "Floor added successfully",
                    Errors = []
                });
            }

            return BadRequest(new ApiResponse<FloorAddResponse>
            {
                Success = false,
                Data = new(),
                Message = "Something went wrong",
                Errors = []
            });
            
        }


        [Authorize(Roles = "Owner")]
        [HttpPost("{id:int}")]
        public async Task<ActionResult> AddFlat(int id, FlatAddRequest model)
        {
            var data = await _ownerService.AddFlatAsync(id, model);

            if(data != null && data.Id > 0)
            {
                return Ok(new ApiResponse<FlatAddResponse>
                {
                    Success = true,
                    Data = data,
                    Message = "Flat added succesfully",
                    Errors = []
                });
            }

            return BadRequest(new ApiResponse<FlatAddResponse>
            {
                Success = false,
                Data = new(),
                Message = "Something goes wrong",
                Errors = []
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpPost("{flatid:int}")]
        public async Task<ActionResult> AddRoom(int flatId, RoomAddRequest model)
        {
            var data = await _ownerService.AddRoomAsync(flatId, model);

            if(data != null && data.Id > 0)
            {
                return Ok(new ApiResponse<RoomAddResponse>
                {
                    Success = true,
                    Data = data,
                    Message = "Room added successfully",
                    Errors = []
                });
            }

            return BadRequest(new ApiResponse<RoomAddResponse>
            {
                Success = false,
                Data = new(),
                Message = "Something goes wrong!",
                Errors = []
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpPost("{roomId:int}")]
        public async Task<ActionResult> AddBed(int roomId, BedAddRequest model)
        {
            var data = await _ownerService.AddBedAsync(roomId, model);

            if(data != null && data.Id > 0)
            {
                return Ok(new ApiResponse<BedAddResponse>
                {
                    Success = true,
                    Data = data,
                    Message = "Bed added successfully.",
                    Errors = []
                });
            }

            return BadRequest(new ApiResponse<BedAddResponse>
            {
                Success = false,
                Data = new(),
                Message = "Something went wrong, try later.",
                Errors = []
            });
        }
    }
}
