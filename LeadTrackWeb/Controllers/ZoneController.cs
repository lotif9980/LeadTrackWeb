using LeadTrackWeb.Helpers;
using LeadTrackWeb.Models;
using LeadTrackWeb.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    [Authorize]
    public class ZoneController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public ZoneController(IUnitofWork unitofwork)
        {
            _unitofWork = unitofwork;
        }


        public IActionResult Index(int page=1, int pageSize=10)
        {
            var zone=_unitofWork.ZoneRepository.GetAll()
                    .OrderBy(x=>x.Id)
                    .AsQueryable()
                    .ToPagedList(page,pageSize);
            return View(zone);
        }

        public IActionResult Save()
        {
            var zone = new Zone
            {
                Code = _unitofWork.ZoneRepository.GenerateCode()
            };
            return View(zone);
        }

        [HttpPost]
        public IActionResult Save(Zone zone)
        {
            bool exestingData=  _unitofWork.ZoneRepository.DuplicateCheck(zone.ZoneName);
            if (exestingData)
            {
                TempData["Message"] = "❌ Already Added";
                TempData["MessageType"] = "danger";
                return View(zone);
            }

            _unitofWork.ZoneRepository.Save(zone);
           var result=  _unitofWork.Complete();

            if(result > 0)
            {
                TempData["Message"] = "✅ Save Successful";
                TempData["MessageType"] = "success";
            }
            else
            {

                TempData["Message"] = "❌ Save Faild";
                TempData["MessageType"] = "danger";
            }
            return RedirectToAction("Save");
        }

    }
}
