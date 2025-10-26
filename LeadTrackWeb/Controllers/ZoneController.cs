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


        public IActionResult Index()
        {
            var zone = _unitofWork.ZoneRepository.GetAll()
                    .OrderBy(x => x.Id)
                    .AsQueryable();
                    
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

        public IActionResult Delete(int id)
        {
            var transactionCheck=_unitofWork.ZoneRepository.truncationCheck(id);
            if (transactionCheck)
            {
                TempData["Message"] = "❌ Already Transaction";
                TempData["MessageType"] = "danger";
                return RedirectToAction("Index");
            }
            
            _unitofWork.ZoneRepository.Delete(id);
            var result= _unitofWork.Complete();

            if (result > 0)
            {
                TempData["Message"] = "✅ Delete Successful";
                TempData["MessageType"] = "success";
            }
            else
            {

                TempData["Message"] = "❌ Delete Faild";
                TempData["MessageType"] = "danger";
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var data =_unitofWork.ZoneRepository.GetById(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Update(Zone zone) 
        {
            _unitofWork.ZoneRepository.Update(zone);
           var result= _unitofWork.Complete();
            if (result > 0)
            {
                TempData["Message"] = "✅ Update Successful";
                TempData["MessageType"] = "success";
            }
            else
            {

                TempData["Message"] = "❌ Update Faild";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("Index");
        }
    }
}
