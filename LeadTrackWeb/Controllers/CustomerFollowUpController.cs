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


        [HttpGet]
        public IActionResult Index(int? status = 0, DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Step 1: Load all follow-up
            var allData = _unitofWork.CustomerFollowUpRepository.GetAll()
                            .OrderByDescending(x => x.Id)
                            .AsQueryable();

            // Step 2: Latest follow-up per customer
            var latestData = allData
                .GroupBy(x => x.CustomerId)
                .Select(g => g.OrderByDescending(x => x.Id).FirstOrDefault())
                .AsQueryable();

            // Step 3: Default date range = current month (if not searched manually)
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                var firstDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var lastDay = firstDay.AddMonths(1).AddDays(-1);

                fromDate = firstDay;
                toDate = lastDay;
            }

            // Step 4: Filter by date
            latestData = latestData.Where(x =>
                x.DiscussionDate >= fromDate.Value &&
                x.DiscussionDate <= toDate.Value);

            // Step 5: Filter by status
            if (status.HasValue && status.Value > 0)
            {
                var leadStatusEnum = (LeadCustomerStatus)status.Value;
                latestData = latestData.Where(x => x.LeadStatus == leadStatusEnum);
            }

            // Step 6: ViewBag (status + date filter info)
            ViewBag.LeadStatusList = System.Enum.GetValues(typeof(LeadCustomerStatus))
                .Cast<LeadCustomerStatus>()
                .Select(e => new SelectListItem
                {
                    Value = ((int)e).ToString(),
                    Text = e.ToString().Replace("_", " ")
                }).ToList();

            ViewBag.CurrentStatus = status ?? 0;
            ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");

            return View(latestData);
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


              var createLeadCustomer = CreateLeadFollowup(model);
              TempData["Message"] = "✅ Save Successful";
              TempData["MessageType"] = "success";
            
            return RedirectToAction("Save");
        }

        #region Save Validation Start
        private LeadCustomerFollowUp CreateLeadFollowup(CustomerFollowUpSVM model)
        {
            var data = new LeadCustomerFollowUp
            {
                CustomerId = model.LCFollowUp.CustomerId,
                DiscussionDate = model.LCFollowUp.DiscussionDate,
                NextFollowUpDate = model.LCFollowUp.NextFollowUpDate,
                LeadStatus = model.LCFollowUp.LeadStatus,
                Notes = "Create From Save",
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

        [HttpGet]
        public IActionResult FilterByStatus(int? status)
        {
            var data = _unitofWork.CustomerFollowUpRepository.GetAll()
                        .OrderByDescending(x => x.Id)
                        .AsQueryable();

            if (status.HasValue && status.Value > 0)
            {
                var leadStatusEnum = (LeadCustomerStatus)status.Value;
                data = data.Where(x => x.LeadStatus == leadStatusEnum);
            }

            var result = data.Select(x => new
            {
                x.Id,
                x.CustomerId,
                x.LeadStatus,
                x.NextFollowUpDate,
                x.DiscussionDate,
                LeadStatusText = ((LeadCustomerStatus)x.LeadStatus).ToString(),
                
            }).ToList();

            return Json(result);
        }


        [HttpGet]
        public IActionResult GetCustomerHistory(int customerId)
        {
            var history = _unitofWork.CustomerFollowUpRepository.GetAll()
                            .Where(x => x.CustomerId == customerId)
                            .OrderByDescending(x => x.Id)
                            .Select(x => new
                            {
                                discussionDate = x.DiscussionDate,
                                nextFollowUpDate = x.NextFollowUpDate,
                                leadStatus = x.LeadStatus.ToString(),
                                remarks = x.Remarks
                            })
                            .ToList();

            return Json(history);
        }


        [HttpGet]
        public IActionResult FollowUpReminders(int? status = 0, DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Step 1: Load all follow-up
            var allData = _unitofWork.CustomerFollowUpRepository.GetAll()
                            .OrderByDescending(x => x.Id)
                            .AsQueryable();

            // Step 2: Latest follow-up per customer
            var latestData = allData
                .GroupBy(x => x.CustomerId)
                .Select(g => g.OrderByDescending(x => x.Id).FirstOrDefault())
                .AsQueryable();

            // Step 3: Default date range = আজকের তারিখ থেকে পরের ৩ দিন পর্যন্ত
            if (!fromDate.HasValue || !toDate.HasValue)
            {
                var today = DateTime.Today;
                fromDate = today;
                toDate = today.AddDays(3);
            }

            // Step 4: Date-only filter (time বাদ)
            latestData = latestData.Where(x =>
                x.NextFollowUpDate.Date >= fromDate.Value.Date &&
                x.NextFollowUpDate.Date <= toDate.Value.Date);

            // Step 5: Filter by status
            if (status.HasValue && status.Value > 0)
            {
                var leadStatusEnum = (LeadCustomerStatus)status.Value;
                latestData = latestData.Where(x => x.LeadStatus == leadStatusEnum);
            }

            // Step 6: ViewBag (status + date filter info)
            ViewBag.LeadStatusList = System.Enum.GetValues(typeof(LeadCustomerStatus))
                .Cast<LeadCustomerStatus>()
                .Select(e => new SelectListItem
                {
                    Value = ((int)e).ToString(),
                    Text = e.ToString().Replace("_", " ")
                }).ToList();

            ViewBag.CurrentStatus = status ?? 0;
            ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");

            return View(latestData);
        }



    }
}
