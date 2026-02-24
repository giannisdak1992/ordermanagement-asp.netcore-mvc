using Microsoft.AspNetCore.Mvc;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;
using OrderManagementApp.Services;

namespace OrderManagementApp.Controllers
{
    public class StaffController : Controller
    {
        private readonly IApplicationService _applicationService;
        public List<Error> ErrorArray { get; set; } = new();
        public StaffController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public IActionResult SignupStaff()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignupStaff(StaffSignupDTO staffSignupDTO)
        {
            if (!ModelState.IsValid)
            {
                foreach (var entry in ModelState.Values)
                {
                    foreach (var error in entry.Errors)
                    {
                        ErrorArray.Add(new Error("", error.ErrorMessage, ""));
                    }
                }

                return View(staffSignupDTO);
            }

            try
            {
                await _applicationService.StaffService.SignupUserStaffAsync(staffSignupDTO);
                return RedirectToAction("Login", "User");
            }
            catch (Exception ex)
            {
                ErrorArray.Add(new Error("", ex.Message, ""));
                ViewData["ErrorArray"] = ErrorArray;
                return View();
            }
        }
    }
}
