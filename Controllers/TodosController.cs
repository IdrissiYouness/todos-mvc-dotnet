using Microsoft.AspNetCore.Mvc;
using todos_mvc_dotnet.Filters;
using todos_mvc_dotnet.Mappers;
using todos_mvc_dotnet.Models;
using todos_mvc_dotnet.Services;
using todos_mvc_dotnet.ViewModels;

namespace todos_mvc_dotnet.Controllers;

[Theme]
[ActionLog]
public class TodosController : Controller
{
    const string TodosSessionKey = "todos";
    ISessionManager _sessionManager;
    IThemeService _themeService;

    public TodosController(ISessionManager sessionManager, IThemeService themeService)
    {
        _sessionManager = sessionManager;
        _themeService = themeService;
    }
    // usage of custom filter attribute for authentication
    [Auth]
    public IActionResult Index()
    {
        
        // we check auth status using this service for now before migrating to filter attribute
        /*if (!_authService.IsAuthenticated(HttpContext))
        {
            return RedirectToAction("Login", "Auth");
        }*/
        
        //possible runtime error if the session data is emplty or not a list of todos without adding new List<To-do>()
        List<Todo> todos = _sessionManager.Get<List<Todo>>(TodosSessionKey, HttpContext) ?? new List<Todo>();
        ViewBag.count = todos.Count;
        ViewBag.Todos = todos;
        return View();
    }

    public IActionResult Add()
    {
        return View();
    }

    public IActionResult Edit()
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
        if (HttpContext.Session.GetString(TodosSessionKey) == null)
        {
            todos = new List<Todo>();
        }
        else
        {
            todos = _sessionManager.Get<List<Todo>>(TodosSessionKey, HttpContext);
        }

        Todo todo = TodoMapper.GetTodoFromTodoAddVm(vm);
        todos.Add(todo);
        
        _sessionManager.Add(TodosSessionKey, todos, HttpContext);
        
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Edit(TodoEditVm vm, int id)
    {
        // id here is referencing the index of the to-do in the list stored in session
        if (!ModelState.IsValid)
        {
            ViewBag.TodoId = id;
            return View(vm);
        }
        
        List<Todo> todos = _sessionManager.Get<List<Todo>>(TodosSessionKey, HttpContext);

        if (id < 0 || id >= todos.Count)
        {
            return NotFound();
        }
        
        todos[id] = TodoMapper.GetTodoFromTodoEditVm(vm); 
        _sessionManager.Add(TodosSessionKey, todos, HttpContext);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        List<Todo> todos = _sessionManager.Get<List<Todo>>(TodosSessionKey, HttpContext);

        if (id < 0 || id >= todos.Count)
        {
            return NotFound();
        }
        
        todos.RemoveAt(id);
        _sessionManager.Add(TodosSessionKey, todos, HttpContext);
        return RedirectToAction(nameof(Index));
    }
    
    [HttpPost]
    public IActionResult ToggleTheme(string theme)
    {
        _themeService.SetTheme(HttpContext, theme);
        return RedirectToAction(nameof(Index));
    }
}