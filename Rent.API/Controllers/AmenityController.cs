using Microsoft.AspNetCore.Mvc;
using Rent.API.Common;
using Rent.Application.Interfaces.IService;
using Rent.Contracts.DTOs.Owner;

namespace Rent.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AmenityController : ControllerBase
    {
        private readonly IAmenityService _Amenityservice;

        public AmenityController(IAmenityService amenity)
        {
            _Amenityservice = amenity;
        }


        [HttpGet("{propId}/{floorId}")]
        public async Task<ActionResult> ListAmenities(int propId, int floorId)
        {
            var amenities = await _Amenityservice.ListAmenities(propId, floorId);

            return Ok(new ApiResponse<List<AmenityResponse>>
            {
                Success = true,
                Data = amenities,
                Message = "NA",
                Errors = []
            });
        }
    }
}
