using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Exceptions;
using OrderManagementApp.Services;
using System.Linq.Expressions;
using System.Security.Claims;

namespace OrderManagementApp.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IApplicationService _applicationService;

        public OrderController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public async  Task<IActionResult> Create()
        {
            await LoadAvailableProductsAsync();
            return View(new OrderCreateDTO {Items = new List<OrderItemCreateDTO> { new OrderItemCreateDTO() }  });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                // the view needs the product list again, otherwise it crashed
                await LoadAvailableProductsAsync();
                return View(dto);
            }
                
            int userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );
            try
            {
                var order = await _applicationService.OrderService.CreateOrderAsync(userId, dto);
                return RedirectToAction("Details", new { orderId = order.Id });
            }
            
            catch (AppException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadAvailableProductsAsync();
                return View(dto);
            }
        }
        /// <summary>
        /// Loads the products that are in stock, for the product dropdown of the create view.
        /// </summary>
     
        private async Task LoadAvailableProductsAsync()
        {
            ViewBag.AvailableProducts = await _applicationService.ProductService.GetAvailableProductsAsync();
        }
        [HttpGet]
        public async Task<IActionResult> Details(int orderId)
        {
            try
            {
                var order = await _applicationService.OrderService.GetOrderByIdAsync(orderId);
                if (order == null)
                    return NotFound();
                var items = await _applicationService.OrderItemService.GetOrderItemsByOrderIdAsync(orderId);
                var viewModel = new OrderDetailsDTO
                {
                    Order = order,
                    Items = items.ToList(),
                    Total = items.Sum(i => i.LineTotal)
                };

                return View(viewModel);
            }

            catch (Exception ex)
            {
                ViewData["Error"] = ex.Message;
                return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            try
            {

                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var orders = await _applicationService.OrderService.GetOrdersByCustomerAsync(userId);

                return View(orders);
            }
            catch (Exception ex)
            {
                ViewData["Error"] = ex.Message;
                return View(new List<Order>());
            }
           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> AllOrders(OrderSearchDTO filters)
        {
            ViewBag.Staff = await _applicationService.StaffService.GetAllActiveStaffAsync();
            var orders = await _applicationService.OrderService.SearchOrdersAsync(filters);

            return View(orders);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> AssignOrderToStaff(int orderId, int staffId)
        {
            await _applicationService.OrderService.AssignOrderToStaffAsync(orderId, staffId);
            return RedirectToAction("AllOrders");
        }

        [Authorize(Roles = "Staff")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            Console.WriteLine("UserId from claim: " + userIdClaim);

            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var orders = await _applicationService.OrderService.GetOrdersByStaffAsync(userId);

            Console.WriteLine("Orders count: " + orders.Count);

            return View(orders);
        }
       
    }
}
