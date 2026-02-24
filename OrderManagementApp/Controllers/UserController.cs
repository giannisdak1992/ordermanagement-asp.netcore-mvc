using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApp.Core.Enums;
using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Services;
using System.Security.Claims;

namespace OrderManagementApp.Controllers
{
    public class UserController : Controller
    {
        private readonly IApplicationService _applicationService;

        public UserController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        // paginated user list
       
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Users(
            int pageNumber = 1,
            int pageSize = 10,
            UserFiltersDTO? filters = null)
        {
            if (filters == null)
            {
                filters = new UserFiltersDTO();
            }

            var users = await _applicationService.UserService
                .GetAllUsersFilteredPaginatedAsync(pageNumber, pageSize, filters);

            return View(users);
        }

       
        [HttpGet]
        public IActionResult Login()
        {
            // if already logged in then redirecting
            if (User.Identity!.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Dashboard", "Admin");

                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Login(UserLoginDTO credentials)
        {
            var user = await _applicationService.UserService
                .VerifyAndGetUserAsync(credentials);

            if (user == null)
            {
                ViewData["ValidateMessage"] =
                    "Error. Username or Password invalid";
                return View();
            }

            string role;

            if (user.UserRole == UserRole.Admin)
            {
                role = "Admin";
            }
            else if (user.UserRole == UserRole.Staff)
            {
                role = "Staff";
            }
            else
            {
                role = "Customer";
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, role)
            };

            if (role == "Staff")
            {
                int staffId = user.Staff?.Id ?? 0; 
                claims.Add(new Claim("StaffId", staffId.ToString()));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );

            return RedirectToAction("Index", "User");
                   
        }
        [HttpGet]
        [Authorize]
        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (User.IsInRole("Customer"))
            {
                return RedirectToAction("Index", "Customer");
            }
            else
            {
                return RedirectToAction("Index", "Order");
            }
        }


        [HttpGet]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "User");
        }
    }
}
