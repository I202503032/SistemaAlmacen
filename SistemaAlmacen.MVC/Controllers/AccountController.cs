using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Services;

namespace SistemaAlmacen.MVC.Controllers;
public class AccountController(ApiClient api) : Controller
{
    [HttpGet] public IActionResult Login() => string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario")) ? View() : RedirectToAction("Index", "Home");
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string usuario, string password)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password)) { ViewBag.Error = "Ingrese usuario y contraseña."; return View(); }
        try { var resultado = await api.LoginAsync(usuario, password); if (resultado is null) { ViewBag.Error = "Usuario o contraseña incorrectos."; return View(); } HttpContext.Session.SetString("Usuario", resultado["nombre"]?.ToString() ?? usuario); HttpContext.Session.SetString("Rol", resultado["rol"]?.ToString() ?? ""); HttpContext.Session.SetString("IdUsuario", resultado["idUsuario"]?.ToString() ?? ""); return RedirectToAction("Index", "Home"); }
        catch (Exception ex) { ViewBag.Error = ex.Message; return View(); }
    }
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Logout() { HttpContext.Session.Clear(); return RedirectToAction(nameof(Login)); }
}
