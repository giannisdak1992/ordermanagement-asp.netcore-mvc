using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApp.Services;

namespace OrderManagementApp.Controllers
{

    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IApplicationService _applicationService;

        public AdminController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalOrders = await _applicationService.OrderService.GetTotalOrdersCountAsync();
            ViewBag.TotalCustomers= await _applicationService.CustomerService.GetTotalCustomersCountAsync();
            ViewBag.TotalStaff = await _applicationService.StaffService.GetTotalStaffCountAsync();
            ViewBag.TotalRevenue = await _applicationService.OrderService.GetTotalRevenueAsync();

            return View();
        }

    }
}
