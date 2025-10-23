using LeadTrackWeb.Enum;
using LeadTrackWeb.Helpers;
using LeadTrackWeb.Models;
using LeadTrackWeb.Repository;
using LeadTrackWeb.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.Reflection;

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

            ViewBag.LeadStatusList = System.Enum.GetValues(typeof(LeadCustomerStatus))
            .Cast<LeadCustomerStatus>()
            .Select(e => new SelectListItem
            {
                Value = ((int)e).ToString(),
                Text = e.ToString().Replace("_", " ")
            }).ToList();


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
            if (!IsValidationFollowup(model))
            {
                TempData["Message"] = "❌ Invalid Data";
                TempData["MessageType"] = "danger";
                return ReturnLeadCustomerFolloup(model);
            }


              var createLeadCustomer = CreateLeadCustomer(model);
              TempData["Message"] = "✅ Save Successful";
              TempData["MessageType"] = "success";
            
            return RedirectToAction("Save");
        }

        #region Save Validation Start
        private LeadCustomerFollowUp CreateLeadCustomer(CustomerFollowUpSVM model)
        {
            var data = new LeadCustomerFollowUp
            {
                CustomerId = model.LCFollowUp.CustomerId,
                DiscussionDate = model.LCFollowUp.DiscussionDate,
                NextFollowUpDate = model.LCFollowUp.NextFollowUpDate,
                LeadStatus = model.LCFollowUp.LeadStatus,
                Notes = model.LCFollowUp.Notes,
                Remarks = model.LCFollowUp.Remarks,
            };
            _unitofWork.CustomerFollowUpRepository.Save(data);
            var result = _unitofWork.Complete();

            return data;
        }
        private bool IsValidationFollowup(CustomerFollowUpSVM model)
        {
            return !(model.LCFollowUp.CustomerId <= 0 ||
                    
                     !model.LCFollowUp.NextFollowUpDate.HasValue ||
                     model.LCFollowUp.LeadStatus <= 0);
        }

        private IActionResult ReturnLeadCustomerFolloup(CustomerFollowUpSVM model)
        {
            var vm = new CustomerFollowUpSVM
            {
                LCFollowUp=new LeadCustomerFollowUp
                {
                   DiscussionDate=model.LCFollowUp.DiscussionDate,
                   CustomerId=model.LCFollowUp.CustomerId,
                   NextFollowUpDate=model.LCFollowUp.NextFollowUpDate,
                   LeadStatus=model.LCFollowUp.LeadStatus,
                   Notes=model.LCFollowUp.Notes,
                   Remarks=model.LCFollowUp.Remarks
                },
                 LeadCustomer = _unitofWork.LeadCustomerRepository.GetAll()
            };

            return View("Save", vm);
        }
        #endregion Save validation End

        public IActionResult Delete(int id)
        {
            _unitofWork.CustomerFollowUpRepository.Delete(id);
           var result=  _unitofWork.Complete();

            SetTempMessage(result > 0, "✅ Save Successful", "❌ Delete Failed");

            return RedirectToAction("Index");
        }

        private void SetTempMessage(bool isSuccess, string successMsg, string failMsg)
        {
            TempData["Message"] = isSuccess ? successMsg : failMsg;
            TempData["MessageType"] = isSuccess ? "success" : "danger";
        }

        [HttpPost]
        public IActionResult SaveFromModal(CustomerFollowUpSVM model)
        {
            try
            {
                if (!IsValidationFollowup(model))
                {
                    return Json(new { success = false, message = "Invalid data" });
                }

                var newFollowUp = new LeadCustomerFollowUp
                {
                    CustomerId = model.LCFollowUp.CustomerId,
                    DiscussionDate = DateTime.Now, 
                    NextFollowUpDate = model.LCFollowUp.NextFollowUpDate,
                    LeadStatus = model.LCFollowUp.LeadStatus,
                    Remarks = model.LCFollowUp.Remarks,
                    Notes = "Updated from modal", 
                };

                _unitofWork.CustomerFollowUpRepository.Save(newFollowUp);
                _unitofWork.Complete();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

      
    }
}
