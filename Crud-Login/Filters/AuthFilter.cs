using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class AuthFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.Session.GetString("User");

        if (user == null)
        {
            context.Result = new RedirectToActionResult("Login", "Auth", null);
        }
    }
}