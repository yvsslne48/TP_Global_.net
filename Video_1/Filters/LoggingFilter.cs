
//Filtre de journalisation (log dans fichier texte)
//Enregistrer pour chaque action :

//Date/Heure

//Login User

//Nom Contrôleur

//Nom Action


using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace Video_1.Filters
{
    public class LoggingFilter : IActionFilter
    {
        private readonly IWebHostEnvironment _env;

        public LoggingFilter(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;

            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string user = http.Session.GetString("login") ?? "Anonyme";
            string controller = context.RouteData.Values["controller"]?.ToString() ?? "";
            string action = context.RouteData.Values["action"]?.ToString() ?? "";

            string line = $"{date} | {user} | {controller} | {action}{Environment.NewLine}";

            // chemin du fichier log
            string logDir = Path.Combine(_env.ContentRootPath, "Logs");
            Directory.CreateDirectory(logDir);

            string logFile = Path.Combine(logDir, "actions.log");

            File.AppendAllText(logFile, line);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // rien après l’action
        }
    }
}
