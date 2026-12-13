using Microsoft.AspNetCore.Mvc;
using Rent.Contracts.DTOs.Owner;
using Rent.UI.Services;

namespace Rent.UI.ViewComponents
{
    public class AmenitiesViewComponent: ViewComponent
    {
        private readonly AmenityService _amenityService;
        public AmenitiesViewComponent(AmenityService amenityService)
        {
            _amenityService = amenityService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string fieldName = "AddFloor.AmenityIds", int propId = 0, int floorId = 0)
        {
            var amenities = await _amenityService.ListAllAmenities(propId, floorId);
            ViewData["FieldName"] = fieldName;
            ViewData["FloorId"] = floorId;
            return View(amenities);
        }
    }
}
