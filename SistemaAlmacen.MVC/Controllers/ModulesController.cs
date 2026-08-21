using Microsoft.AspNetCore.Mvc;
using SistemaAlmacen.MVC.Models;
using SistemaAlmacen.MVC.Services;
using System.Text.Json.Nodes;

namespace SistemaAlmacen.MVC.Controllers;
public class ModulesController(ApiClient api) : Controller
{
    private bool Autenticado => !string.IsNullOrEmpty(HttpContext.Session.GetString("Usuario"));
    private static ModuleDefinition Obtener(string modulo) => Modules.All.TryGetValue(modulo, out var definition) ? definition : throw new ArgumentException("Módulo no válido.");
    public async Task<IActionResult> Index(string modulo)
    {
        if (!Autenticado) return RedirectToAction("Login", "Account");
        try { var module = Obtener(modulo); return View(new ModulePageViewModel { Module = module, Items = await api.ListarAsync(module.Key) }); }
        catch (Exception ex) { return View(new ModulePageViewModel { Module = Obtener(modulo), Error = ex.Message }); }
    }
    [HttpGet] public async Task<IActionResult> Form(string modulo, int? id)
    {
        if (!Autenticado) return RedirectToAction("Login", "Account");
        var module = Obtener(modulo); JsonObject? item = null;
        if (id is not null) item = (await api.ListarAsync(module.Key)).FirstOrDefault(x => x[module.IdField]?.GetValue<int>() == id);
        return View(new ModulePageViewModel { Module = module, Item = item });
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Form(string modulo, int? id, IFormCollection form)
    {
        if (!Autenticado) return RedirectToAction("Login", "Account");
        var module = Obtener(modulo); var datos = new JsonObject();
        foreach (var field in module.Fields)
        {
            var value = form[field.Name].ToString();
            if (field.Type == "checkbox") datos[field.Name] = value == "on";
            else if (field.Type == "number") datos[field.Name] = int.TryParse(value, out var number) ? number : 0;
            else datos[field.Name] = string.IsNullOrWhiteSpace(value) ? null : value;
        }
        try { await api.GuardarAsync(module.Key, id, datos); TempData["Success"] = id is null ? "Registro creado correctamente." : "Registro actualizado correctamente."; return RedirectToAction(nameof(Index), new { modulo }); }
        catch (Exception ex) { return View(new ModulePageViewModel { Module = module, Item = datos, Error = ex.Message }); }
    }
}
