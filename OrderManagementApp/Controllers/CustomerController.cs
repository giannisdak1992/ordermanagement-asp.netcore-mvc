using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;
using OrderManagementApp.Services;

namespace OrderManagementApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IApplicationService _applicationService;
        public List<Error> ErrorArray { get; set; } = new();
        public CustomerController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public IActionResult SignupCustomer()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignupCustomer(CustomerSignupDTO customerSignupDTO)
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

                return View(customerSignupDTO);
            }

            try
            {
                await _applicationService.CustomerService.SignupUserCustomerAsync(customerSignupDTO);
                return RedirectToAction("Login", "User");
            }
            catch (Exception ex)
            {
                ErrorArray.Add(new Error("", ex.Message, ""));
                ViewData["ErrorArray"] = ErrorArray;
                return View();
            }
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
