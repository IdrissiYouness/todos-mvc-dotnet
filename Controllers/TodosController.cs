using Microsoft.AspNetCore.Mvc;
using todos_mvc_dotnet.ViewModels;

namespace todos_mvc_dotnet.Controllers;

public class TodosController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(TodoAddVm vm)
    {
        return View();
    }
}