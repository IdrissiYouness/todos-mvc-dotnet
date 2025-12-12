using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using todos_mvc_dotnet.Services;

namespace todos_mvc_dotnet.Filters;

public class AuthAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();

        if (!authService.IsAuthenticated(context.HttpContext))
        {
            context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
        
        base.OnActionExecuting(context);
    }
}