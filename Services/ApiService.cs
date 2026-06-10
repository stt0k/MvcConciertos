using System.Net.Http.Json;
using MvcConciertos.Models;

namespace MvcConciertos.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpClientFactory _httpClientFactory;

    public ApiService(HttpClient httpClient, IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClient;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<EventoViewModel>> GetEventosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<EventoViewModel>>("api/eventos") ?? [];
    }

    public async Task<List<CategoriaViewModel>> GetCategoriasAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<CategoriaViewModel>>("api/eventos/categorias") ?? [];
    }

    public async Task<List<EventoViewModel>> GetEventosPorCategoriaAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<List<EventoViewModel>>($"api/eventos/categoria/{id}") ?? [];
    }

    public async Task<string> PreguntarAsync(string pregunta)
    {
        var chatClient = _httpClientFactory.CreateClient("ChatApi");
        var response = await chatClient.PostAsJsonAsync("api/chat", new { pregunta });
        if (!response.IsSuccessStatusCode)
            return "Error al contactar con la IA";
        var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
        return result?.Respuesta ?? "No se pudo obtener respuesta";
    }
}
