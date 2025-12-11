using Microsoft.AspNetCore.Mvc;
using todos_mvc_dotnet.Mappers;
using todos_mvc_dotnet.Models;
using todos_mvc_dotnet.Services;
using todos_mvc_dotnet.ViewModels;

namespace todos_mvc_dotnet.Controllers;

public class TodosController : Controller
{
    const string SessionKey = "todos";
    ISessionManager _sessionManager;

    public TodosController(ISessionManager sessionManager)
    {
        _sessionManager = sessionManager;
    }
    public IActionResult Index()
    {
        List<Todo> todos = _sessionManager.Get<List<Todo>>(SessionKey, HttpContext);
        ViewBag.count = todos.Count;
        return View();
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(TodoAddVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }
        
        List<Todo> todos;
        if (HttpContext.Session.GetString(SessionKey) == null)
        {
            todos = new List<Todo>();
        }
        else
        {
            todos = _sessionManager.Get<List<Todo>>(SessionKey, HttpContext);
        }

        Todo todo = TodoMapper.GetTodoFromTodoAddVm(vm);
        todos.Add(todo);
        
        _sessionManager.Add(SessionKey, todos, HttpContext);
        
        return RedirectToAction(nameof(Index));
    }
}