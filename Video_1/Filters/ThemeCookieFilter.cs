using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Video_1.Filters
{
    public class ThemeCookieFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;
            var controller = context.Controller as Controller;

            if (controller == null)
                return;

            // Lire la valeur du thème depuis le cookie
            if (http.Request.Cookies.TryGetValue("theme", out var theme) &&
                !string.IsNullOrEmpty(theme))
            {
                controller.ViewBag.Theme = theme;
            }
            else
            {
                // valeur par défaut
                controller.ViewBag.Theme = "light";
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // ne rien faire ici
            // On laisse SetTheme gérer l'écriture du cookie
        }
    }
}
