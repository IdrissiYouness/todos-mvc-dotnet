using Microsoft.AspNetCore.Mvc.Filters;
using todos_mvc_dotnet.Services;

namespace todos_mvc_dotnet.Filters;

public class ActionLogAttribute : ActionFilterAttribute
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        var logService = context.HttpContext.RequestServices.GetRequiredService<ILogService>();
        var sessionManager = context.HttpContext.RequestServices.GetRequiredService<ISessionManager>();
        
        // here we assume that the username is stored in session under the key "Username"
        // the model user (form) is not present yet in authentication phase
        
        // todo : i will quick fix this storing the username in session during login 
        var user = sessionManager.Get<String>("Username", context.HttpContext) ?? "Anonymous";
        var controller = context.RouteData.Values["controller"]?.ToString() ?? "UnknownController";
        var actionName = context.RouteData.Values["action"]?.ToString() ?? "UnknownAction";
        
        logService.LogAction(user, controller, actionName);
        
        base.OnActionExecuted(context); 
    }
}