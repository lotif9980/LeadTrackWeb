using LeadTrackWeb.Helpers;
using LeadTrackWeb.Models;
using LeadTrackWeb.Repository;
using LeadTrackWeb.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace LeadTrackWeb.Controllers
{
    public class CustomerFollowUpController : Controller
    {
        protected readonly IUnitofWork _unitofWork;
        public CustomerFollowUpController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }


        public IActionResult Index(int page=1, int pageSize=10)
        {
            var data=_unitofWork.CustomerFollowUpRepository.GetAll()
                    .OrderByDescending(x=>x.Id)
                    .AsQueryable()
                    .ToPagedList(page, pageSize);
            return View(data);
        }

        [HttpGet]
        public IActionResult Save()
        {
            var data = new CustomerFollowUpSVM
            {
                LeadCustomer=_unitofWork.LeadCustomerRepository.GetAll()
            };
            return View(data);
        }

        [HttpPost]
        public IActionResult Save(CustomerFollowUpSVM model)
        {
            var data = new LeadCustomerFollowUp
            {
                CustomerId=model.LCFollowUp.CustomerId,
                DiscussionDate=model.LCFollowUp.DiscussionDate,
                NextFollowUpDate=model.LCFollowUp.NextFollowUpDate,
                LeadStatus=model.LCFollowUp.LeadStatus,
                Notes=model.LCFollowUp.Notes,
                Remarks=model.LCFollowUp.Remarks,
            };

            _unitofWork.CustomerFollowUpRepository.Save(data);
            var result= _unitofWork.Complete();
            if (result > 0)
            {
                TempData["Message"] = "✅ Save Successful";
                TempData["MessageType"] = "success";
            }
            else
            {

                TempData["Message"] = "❌ save Faild";
                TempData["MessageType"] = "danger";
            }
            return RedirectToAction("Index");
        }

    }
}
