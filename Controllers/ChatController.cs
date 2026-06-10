using Microsoft.AspNetCore.Mvc;
using MvcConciertos.Services;

namespace MvcConciertos.Controllers;

public class ChatController : Controller
{
    private readonly ApiService _api;

    public ChatController(ApiService api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(string pregunta)
    {
        if (string.IsNullOrWhiteSpace(pregunta))
        {
            ViewBag.Error = "Escribe una pregunta";
            return View();
        }

        var respuesta = await _api.PreguntarAsync(pregunta);
        ViewBag.Respuesta = respuesta;
        ViewBag.Pregunta = pregunta;
        return View();
    }
}
