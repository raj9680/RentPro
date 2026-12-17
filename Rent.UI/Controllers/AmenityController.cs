using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rent.UI.Services;

namespace Rent.UI.Controllers
{
    [Route("[controller]/[action]")]
    public class AmenityController : Controller
    {
        private readonly AmenityService _amenityService;

        public AmenityController(AmenityService amenityService)
        {
            _amenityService = amenityService;
        }


        [Authorize(Roles ="Owner")]
        [HttpPost("{floorId:int}/{amenityId:int}")]
        public async Task<JsonResult> AddAmenity(int floorId, int amenityId)
        {
            if (floorId <= 0 || amenityId <= 0)
                return Json(new { success = false, message = "Invalid IDs." });

            var data = await _amenityService.AddAmenity(floorId, amenityId);

            return Json(data);
        }


        [Authorize(Roles ="Owner")]
        [HttpDelete("{amenityId:int}/{floorId:int}")]
        public async Task<JsonResult> RemoveAmenity(int amenityId, int floorId)
        {
            if (floorId <= 0 || amenityId <= 0)
            {
                return Json(new { success = false, message = "Invalid IDs" });
            }

            var data = await _amenityService.RemoveAmenity(amenityId, floorId);

            return Json(data);
        }
    } 
}
