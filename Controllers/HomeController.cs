using Microsoft.AspNetCore.Mvc;
using MvcConciertos.Models;
using MvcConciertos.Services;

namespace MvcConciertos.Controllers;

public class HomeController : Controller
{
    private readonly ApiService _api;

    public HomeController(ApiService api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var eventos = await _api.GetEventosAsync();
        return View(eventos);
    }

    public async Task<IActionResult> Categorias()
    {
        var categorias = await _api.GetCategoriasAsync();
        return View(categorias);
    }

    public async Task<IActionResult> PorCategoria(int id)
    {
        var eventos = await _api.GetEventosPorCategoriaAsync(id);
        ViewBag.CategoriaNombre = eventos.FirstOrDefault()?.Categoria ?? "Categoría";
        return View(eventos);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
