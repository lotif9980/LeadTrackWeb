using LeadTrackWeb.Helpers;
using LeadTrackWeb.Models;
using LeadTrackWeb.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    [Authorize]
    public class BusinesController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public BusinesController(IUnitofWork unitofwork)
        {
            _unitofWork = unitofwork;
        }

        public IActionResult Index()
        {
           var data= _unitofWork.BusinesRepository.GetAll()
                    .OrderBy(x=>x.Id)
                    .AsQueryable();

            return View(data);
        }

        public IActionResult Save()
        {
            var data = new Busines
            {
                Code=_unitofWork.BusinesRepository.GenerateCode()
            };
            return View(data);
        }

        [HttpPost]
        public IActionResult Save(Busines busines)
        {
            bool exestingData = _unitofWork.BusinesRepository.DuplicateCheck(busines.BusinesName);
            if (exestingData)
            {
                TempData["Message"] = "❌ Already Added";
                TempData["MessageType"] = "danger";
                return View(busines);
            }

            _unitofWork.BusinesRepository.Save(busines);
            var result = _unitofWork.Complete();

            if (result > 0)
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

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var data =_unitofWork.BusinesRepository.GetById(id);
            return View(data);
        }


        [HttpPost]
        public IActionResult Update(Busines busines)
        {
            _unitofWork.BusinesRepository.Update(busines);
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
    
        

        public IActionResult Delete(int id)
        {
            var transactionCheck=_unitofWork.BusinesRepository.TransactionCheck(id);
            if (transactionCheck)
            {
                TempData["Message"] = "❌ Delete Faild, Already Transaction";
                TempData["MessageType"] = "danger";
                return RedirectToAction("Index");
            }
            _unitofWork.BusinesRepository.Delete(id);
           var result=  _unitofWork.Complete();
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


    }
}
