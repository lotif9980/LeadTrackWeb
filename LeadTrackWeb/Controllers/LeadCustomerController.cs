using LeadTrackWeb.Helpers;
using LeadTrackWeb.Models;
using LeadTrackWeb.Repository;
using LeadTrackWeb.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    public class LeadCustomerController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public LeadCustomerController(IUnitofWork unitofwork)
        {
            _unitofWork = unitofwork;
        }


        public IActionResult Index(int page=1, int pageSize=10)
        {
            var data =_unitofWork.LeadCustomerRepository.GetAll()
                        .OrderBy(x=>x.Id)
                        .AsQueryable()
                        .ToPagedList(page, pageSize);
            return View(data);
        }


        [HttpGet]
        public IActionResult Save()
        {
            var data = new LeadCustomerSVM
            {
               LeadCustomer=new Models.LeadCustomer
               {
                   Code=_unitofWork.LeadCustomerRepository.GenerateCode()
               },
               Busines=_unitofWork.BusinesRepository.GetAll(),
               Zones=_unitofWork.ZoneRepository.GetAll()
              
            };
            return View(data);
        }


        [HttpPost]
        public IActionResult Save(LeadCustomerSVM model)
        {
            var data = new LeadCustomer
            {
                Id=model.LeadCustomer.Id,
                BusinessName=model.LeadCustomer.BusinessName,
                PersonName=model.LeadCustomer.PersonName,
                Code=model.LeadCustomer.Code,
                Phone=model.LeadCustomer.Phone,
                Address=model.LeadCustomer.Address,
                ZoneId=model.LeadCustomer.ZoneId,
                BusinessType=model.LeadCustomer.BusinessType,
                Note=model.LeadCustomer.Note
            };

            _unitofWork.LeadCustomerRepository.Save(data);
            var result= _unitofWork.Complete();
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
            return RedirectToAction("Index");
        }

    }
}
