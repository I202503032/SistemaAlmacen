using Microsoft.AspNetCore.Mvc;

namespace SistemaAlmacen.MVC.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario")) ? RedirectToAction("Login", "Account") : View();
}
