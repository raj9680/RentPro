using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rent.API.Common;
using Rent.Application.Interfaces.IService;
using Rent.Contracts.DTOs.Owner;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Rent.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AmenityController : ControllerBase
    {
        private readonly IAmenityService _amenityService;

        public AmenityController(IAmenityService amenity)
        {
            _amenityService = amenity;
        }


        [HttpGet("{propId}/{floorId}")]
        public async Task<ActionResult> ListAmenities(int propId, int floorId)
        {
            var amenities = await _amenityService.ListAmenities(propId, floorId);

            return Ok(new ApiResponse<List<AmenityResponse>>
            {
                Success = true,
                Data = amenities,
                Message = "NA",
                Errors = []
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpPost("{floorId:int}/{amenityId:int}")]
        public async Task<ActionResult> AddAmenity(int floorId, int amenityId)
        {
            if(floorId > 0 && amenityId > 0)
            {
                int data = await _amenityService.AddAmenityAsync(floorId, amenityId);

                if (data > 0)
                {
                    return Ok(new ApiResponse<int>
                    {
                        Success = true,
                        Data = data,
                        Message = "Amenity added successfully",
                        Errors = []
                    });
                }
            }

            return BadRequest(new ApiResponse<AmenityResponse>
            {
                Success = false,
                Data = new(),
                Message = "Amenity not added",
                Errors = []
            });
        }


        [Authorize(Roles ="Owner")]
        [HttpDelete("{amenityId:int}/{floorId:int}")]
        public async Task<ActionResult> RemoveAmenity(int amenityId, int floorId)
        {
            if(floorId>0 && amenityId > 0)
            {
                int i = await _amenityService.RemoveAmenityAsync(amenityId, floorId);

                if(i > 0)
                {
                    return Ok(new ApiResponse<string>
                    {
                        Success = true,
                        Data = $"{i} Records deleted",
                        Message = "Record deleted successfully",
                        Errors= []
                    });
                }
            }

            return BadRequest(new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong, try later"
            });
        }
    }
}
