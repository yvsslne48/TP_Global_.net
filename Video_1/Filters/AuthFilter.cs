using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Video_1.Filters
{
    public class AuthFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();

            // actions li ma bghinach n3tihom l'auth
            if (controller == "Home" &&
                (action == "Login" || action == "SetTheme"))
            {
                return; // mandir walu, khalih ykml normal
            }

            var login = context.HttpContext.Session.GetString("login");

            if (string.IsNullOrEmpty(login))
            {
                context.Result = new RedirectToActionResult("Login", "Home", null);
            }
        }
    }
}
