using Microsoft.AspNetCore.Mvc;

namespace Video_1.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string login, string password)
        {
            // 1) vérifier que les champs ne sont pas vides
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Login et mot de passe obligatoires";
                return View();
            }

            // 2) règle : login doit être égal au password
            if (login != password)
            {
                ViewBag.Error = "Login ou mot de passe incorrect";
                return View();
            }

            // 3) enregistrer utilisateur dans la session
            HttpContext.Session.SetString("login", login);

            // 4) redirection vers Todos après login
            return RedirectToAction("Index", "Todos");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("login");
            return RedirectToAction("Login");
        }

        public IActionResult SetTheme(string theme)
        {
            if (string.IsNullOrWhiteSpace(theme))
            {
                theme = "light";
            }

            HttpContext.Response.Cookies.Append("theme", theme, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });

            // nrdo page li ja mnha (Todos/Index)
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("Index", "Todos");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
