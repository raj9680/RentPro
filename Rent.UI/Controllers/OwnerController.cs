using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rent.Contracts.DTOs.Owner;
using Rent.UI.Services;
using Rent.UI.Services.Api;
using Rent.UI.ViewModels;

namespace Rent.UI.Controllers
{
    [Route("[controller]/[action]")]
    public class OwnerController : Controller
    {
        private readonly OwnerService _ownerService;
        public OwnerController(OwnerService ownerService)
        {
            _ownerService = ownerService;
        }


        [HttpGet]
        [Authorize(Roles = "Owner")]
        public IActionResult Dashboard()
        {
            return View();
        }


        [HttpGet]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Properties([FromQuery] int page = 1)
        {
            PropertySummaryResponse res = await _ownerService.ListPropertiesAsync(page);
            if(res != null)
                return View(res);

            return View();
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Property(int id)
        {
            ApiResult<PropertyHierarchyResponse> result = await _ownerService.GetPropertyHierarchyAsync(id);

            if(!result.Success || result.Data == null)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction("Properties");
            }

            var data = new SinglePropertyViewModel
            {
                Property = result.Data,
                ListFloors = result.Data.Floors,
                AddFloor = new FloorAddRequest()
            };

            return View(data);
        }


        [HttpGet]
        public async Task<IActionResult> AddProperty()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProperty(PropertyAddRequest model)
        {
            if(model.Name != null)
            {
                var data = await _ownerService.AddProperty(model);

                if(data.Data != null && data.Data.Name != null && data.Data.Id > 0)
                {
                    ViewBag.Id = data.Data.Id;
                    ViewBag.Name = data.Data.Name;
                }
            }
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> SpaceStatus()
        {
            return View();
        }


        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> AddFloor(int propId, SinglePropertyViewModel model)
        {
            if(model.AddFloor.Name == null)
            {
                return new JsonResult(model.AddFloor);
            }

            var result = await _ownerService.AddFloorResponseAsync(propId, model.AddFloor);

            if(result != null && result.Data != null && result.Data.Id > 0)
            {
                return new JsonResult(result.Data);
            }
            return new JsonResult(result);
        }


        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<ActionResult> AddFlat(int floorId, SinglePropertyViewModel model)
        {
            if (model.AddFlat.Name == null)
            {
                return new JsonResult(model.AddFlat);
            }

            var result = await _ownerService.AddFlatAsync(floorId, model.AddFlat);

            if(result != null && result.Data != null && result.Data.Id > 0)
            {
                return new JsonResult(result.Data);
            }

            return new JsonResult(result);
        }


        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> AddRoom(int flatId, SinglePropertyViewModel model)
        {
            if(model.AddRoom.Name == null)
            {
                return new JsonResult(model.AddRoom);
            }

            var result = await _ownerService.AddRoomAsync(flatId, model.AddRoom);

            if (result != null && result.Data != null && result.Data.Id > 0)
            {
                return new JsonResult(result.Data);
            }

            return new JsonResult(result);
        }


        [HttpPost]
        [Authorize(Roles ="Owner")]
        public async Task<IActionResult> AddBed(int roomId,  SinglePropertyViewModel model)
        {
            if(model.AddBed.Name == null)
            {
                return new JsonResult(model.AddBed);
            }

            var result = await _ownerService.AddBedAsync(roomId, model.AddBed);

            if( result != null && result.Data != null && result.Data.Id > 0)
            {
                return new JsonResult(result.Data);
            }

            return new JsonResult(result);
        }
    }
}
