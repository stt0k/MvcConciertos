namespace MvcConciertos.Models;

public class EventoViewModel
{
    public int IdEvento { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Artista { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public string? Categoria { get; set; }
    public string ImagenUrl { get; set; } = string.Empty;
}
