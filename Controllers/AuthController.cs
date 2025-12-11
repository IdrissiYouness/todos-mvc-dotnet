using Microsoft.AspNetCore.Mvc;
using todos_mvc_dotnet.Services;
using todos_mvc_dotnet.ViewModels;

namespace todos_mvc_dotnet.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    public IActionResult Login()
    {
        if (_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToAction(nameof(Index), "Todos");
        }
        return View();
    }
    
    [HttpPost]
    public IActionResult Login(LoginVm vm)
    {
        if (ModelState.IsValid)
        {
            if (vm.Password == "admin")
            {
                // i dont know if this safe yet but this line is needed to show the error in the view
                _authService.Login(HttpContext);
                return RedirectToAction("Index", "Todos");
            }
        }
        ModelState.AddModelError("", "Invalid username or password");
        return View();
    }
    
}