using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using todos_mvc_dotnet.Services;

namespace todos_mvc_dotnet.Filters;

public class ThemeAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var themeService = context.HttpContext.RequestServices.GetRequiredService<IThemeService>();
        var theme = themeService.GetTheme(context.HttpContext);
        context.HttpContext.Items["Theme"] = theme;

        if (context.Controller is Controller controller)
        {
            controller.ViewBag.Theme = theme;
        }
        
        base.OnActionExecuting(context);
    }
}