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


        public IActionResult Index()
        {
            var data =_unitofWork.LeadCustomerRepository.GetAll()
                        .OrderBy(x=>x.Id)
                        .AsQueryable();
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
            if (!IsValidLeadCustomer(model))
            {
                TempData["Message"] = "❌ Invalid Data";
                TempData["MessageType"] = "danger";
                return ReturnLeadCustomer(model);
            }

            if (IsLeadCustomerDuplicate(model))
            {
                TempData["Message"] = "❌ Already Added";
                TempData["MessageType"] = "danger";
                return ReturnLeadCustomer(model);
            }

            var leadcustomer = CreateLeadCustomer(model);
            CreateLeadFollowup(leadcustomer, model); // pass both

            TempData["Message"] = "✅ Save Successful";
            TempData["MessageType"] = "success";

            return RedirectToAction("Save");
        }

        public IActionResult Edit(int id)
        {
            var leadCustomer = _unitofWork.LeadCustomerRepository.GetById(id);

            var data = new LeadCustomerSVM
            {
                LeadCustomer = leadCustomer,
                Busines = _unitofWork.BusinesRepository.GetAll(),
                Zones = _unitofWork.ZoneRepository.GetAll()
            };
            return View(data);
        }


        public IActionResult Update(LeadCustomerSVM model)
        {
            if (!IsValidLeadCustomer(model))
            {
                TempData["Message"] = "❌ Invalid Data";
                TempData["MessageType"] = "danger";
                return ReturnLeadCustomer(model);
            }

            if (IsLeadCustomerDuplicate(model))
            {
                TempData["Message"] = "❌ Already Added";
                TempData["MessageType"] = "danger";
                return ReturnLeadCustomer(model);
            }

            var leadcustomer = UpdateSave(model);
           

            TempData["Message"] = "✅ Save Successful";
            TempData["MessageType"] = "success";


            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var TransactionCheck=_unitofWork.LeadCustomerRepository.TransactionCheck(id);
            if (TransactionCheck)
            {
                TempData["Message"] = "❌ Delete Faild, Already Transaction";
                TempData["MessageType"] = "danger";
                return RedirectToAction("Index");
            }

            _unitofWork.LeadCustomerRepository.Delete(id);
            var result= _unitofWork.Complete();
            SetTempMessage(result > 0, "✅ Delete Successful", "❌ Delete Failed");

            return RedirectToAction("Index");
        }

        private bool IsValidLeadCustomer(LeadCustomerSVM model)
        {
            return !(
                string.IsNullOrWhiteSpace(model.LeadCustomer.BusinessName) ||
                string.IsNullOrWhiteSpace(model.LeadCustomer.Phone) ||
                string.IsNullOrWhiteSpace(model.LeadCustomer.Address) ||
                model.LeadCustomer.ZoneId <= 0 ||
                model.LeadCustomer.BusinessType <= 0
            );
        }
        private IActionResult ReturnLeadCustomer(LeadCustomerSVM model)
        {
            var vm = new LeadCustomerSVM
            {
                LeadCustomer=new LeadCustomer
                {
                    Code=_unitofWork.LeadCustomerRepository.GenerateCode(),
                    BusinessName=model.LeadCustomer.BusinessName,
                    PersonName=model.LeadCustomer.PersonName,
                    Phone = model.LeadCustomer.Phone,
                    Address = model.LeadCustomer.Address,
                    ZoneId = model.LeadCustomer.ZoneId,
                    BusinessType = model.LeadCustomer.BusinessType,
                    Note = model.LeadCustomer.Note
                },
                Busines=_unitofWork.BusinesRepository.GetAll(),
                Zones=_unitofWork.ZoneRepository.GetAll()
            };
            return View("Save",vm);
        }

        private bool IsLeadCustomerDuplicate(LeadCustomerSVM model)
        {
            return _unitofWork.LeadCustomerRepository.DuplicateCheck(model.LeadCustomer.Phone,model.LeadCustomer.Id);
        }

      

        private LeadCustomer CreateLeadCustomer(LeadCustomerSVM model)
        {
            var leadCustomer = new LeadCustomer
            {
                Id = model.LeadCustomer.Id,
                BusinessName = model.LeadCustomer.BusinessName,
                PersonName = model.LeadCustomer.PersonName,
                Code = model.LeadCustomer.Code,
                Phone = model.LeadCustomer.Phone,
                Address = model.LeadCustomer.Address,
                ZoneId = model.LeadCustomer.ZoneId,
                BusinessType = model.LeadCustomer.BusinessType,
                Note = model.LeadCustomer.Note
            };

            _unitofWork.LeadCustomerRepository.Save(leadCustomer);
            _unitofWork.Complete();
            return leadCustomer;
        }

        private LeadCustomerFollowUp CreateLeadFollowup(LeadCustomer leadCustomer, LeadCustomerSVM model)
        {
            var data = new LeadCustomerFollowUp
            {
                CustomerId = leadCustomer.Id,
                DiscussionDate = DateTime.Now,
                NextFollowUpDate = DateTime.Now,
                LeadStatus = Enum.LeadCustomerStatus.New,
                Notes = "Initial Entry",
                Remarks = model.LeadCustomer.Note
            };

            _unitofWork.CustomerFollowUpRepository.Save(data);
            _unitofWork.Complete();

            return data;
        }

        private LeadCustomer UpdateSave(LeadCustomerSVM model)
        {
            var leadCustomer = new LeadCustomer
            {
                Id = model.LeadCustomer.Id,
                BusinessName = model.LeadCustomer.BusinessName,
                PersonName = model.LeadCustomer.PersonName,
                Code = model.LeadCustomer.Code,
                Phone = model.LeadCustomer.Phone,
                Address = model.LeadCustomer.Address,
                ZoneId = model.LeadCustomer.ZoneId,
                BusinessType = model.LeadCustomer.BusinessType,
                Note = model.LeadCustomer.Note,
                CreatedDate=DateTime.Now
            };

            _unitofWork.LeadCustomerRepository.Update(leadCustomer);
            _unitofWork.Complete();
            return leadCustomer;
        }



        private void SetTempMessage(bool isSuccess, string successMsg, string failMsg)
        {
            TempData["Message"] = isSuccess ? successMsg : failMsg;
            TempData["MessageType"] = isSuccess ? "success" : "danger";
        }
    }
}
