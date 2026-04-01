using Microsoft.AspNetCore.Mvc;
using Password.DTOs;
using Password.Services.Interfaces;

namespace Password.Controllers
{
    public class AuthController : Controller
    {
        readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterDto obj)
        {
            if(!ModelState.IsValid)
            {
                return View(obj);
            }

            _authService.Register(obj);
            return RedirectToAction("Users");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost] 
        public IActionResult Login(LoginDto obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            var user = _authService.Login(obj);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Невірний Email або пароль");
                return View(obj);
            }

            return RedirectToAction("Good");
        }

        [HttpGet]
        public IActionResult Users()
        {
            var users = _authService.GetAllUsers();
            return View(users);
        }

        [HttpGet]
        public IActionResult Good()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
