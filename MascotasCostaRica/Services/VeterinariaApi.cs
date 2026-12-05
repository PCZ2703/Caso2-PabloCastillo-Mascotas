using System.Net.Http.Json;
using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Services;

public class VeterinariaApi : IVeterinariaApi
{
    private readonly HttpClient _http;

    public VeterinariaApi(HttpClient http) // HttpClient tipado, lo inyecta AddHttpClient
    {
        _http = http;
    }

    public Task<Respuesta<List<DuennoDto>>> ListarDuennosAsync(CancellationToken cancellationToken = default)
        => EnviarAsync<List<DuennoDto>>(HttpMethod.Get, "api/duennos", null, cancellationToken);

    public Task<Respuesta<DuennoDto>> ObtenerDuennoAsync(int id, CancellationToken cancellationToken = default)
        => EnviarAsync<DuennoDto>(HttpMethod.Get, $"api/duennos/{id}", null, cancellationToken);

    public Task<Respuesta<DuennoDto>> CrearDuennoAsync(DuennoDto dto, CancellationToken cancellationToken = default)
        => EnviarAsync<DuennoDto>(HttpMethod.Post, "api/duennos", dto, cancellationToken);

    public Task<Respuesta<DuennoDto>> EditarDuennoAsync(int id, DuennoDto dto, CancellationToken cancellationToken = default)
        => EnviarAsync<DuennoDto>(HttpMethod.Put, $"api/duennos/{id}", dto, cancellationToken);

    public Task<Respuesta<bool>> EliminarDuennoAsync(int id, CancellationToken cancellationToken = default)
        => EnviarAsync<bool>(HttpMethod.Delete, $"api/duennos/{id}", null, cancellationToken);

    public Task<Respuesta<List<MascotaDto>>> ListarMascotasAsync(int? duennoId = null, CancellationToken cancellationToken = default)
        => EnviarAsync<List<MascotaDto>>(HttpMethod.Get, duennoId.HasValue ? $"api/mascotas?duennoId={duennoId}" : "api/mascotas", null, cancellationToken);

    public Task<Respuesta<MascotaDto>> ObtenerMascotaAsync(int id, CancellationToken cancellationToken = default)
        => EnviarAsync<MascotaDto>(HttpMethod.Get, $"api/mascotas/{id}", null, cancellationToken);

    public Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto dto, CancellationToken cancellationToken = default)
        => EnviarAsync<MascotaDto>(HttpMethod.Post, "api/mascotas", dto, cancellationToken);

    public Task<Respuesta<MascotaDto>> EditarMascotaAsync(int id, MascotaDto dto, CancellationToken cancellationToken = default)
        => EnviarAsync<MascotaDto>(HttpMethod.Put, $"api/mascotas/{id}", dto, cancellationToken);

    public Task<Respuesta<bool>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default)
        => EnviarAsync<bool>(HttpMethod.Delete, $"api/mascotas/{id}", null, cancellationToken);

    public Task<Respuesta<List<CitaDto>>> ListarCitasFuturasAsync(CancellationToken cancellationToken = default)
        => EnviarAsync<List<CitaDto>>(HttpMethod.Get, "api/citas/futuras", null, cancellationToken);

    public Task<Respuesta<List<CitaDto>>> ListarHistorialAsync(int mascotaId, CancellationToken cancellationToken = default)
        => EnviarAsync<List<CitaDto>>(HttpMethod.Get, $"api/mascotas/{mascotaId}/citas", null, cancellationToken);

    public Task<Respuesta<CitaDto>> AgendarCitaAsync(CitaDto dto, CancellationToken cancellationToken = default)
        => EnviarAsync<CitaDto>(HttpMethod.Post, "api/citas", dto, cancellationToken);

    /// <summary>
    /// Envia una peticion a la API y lee su Respuesta.
    /// </summary>
    /// <typeparam name="T">Tipo del dato que devuelve la API.</typeparam>
    /// <param name="metodo">Metodo HTTP.</param>
    /// <param name="ruta">Ruta relativa de la API.</param>
    /// <param name="cuerpo">Objeto a enviar como JSON, o null.</param>
    /// <param name="cancellationToken">Token para cancelar la peticion.</param>
    /// <returns>La Respuesta de la API, o una Respuesta de error 503 si no se pudo contactar.</returns>
    private async Task<Respuesta<T>> EnviarAsync<T>(HttpMethod metodo, string ruta, object? cuerpo, CancellationToken cancellationToken)
    {
        try
        {
            using var peticion = new HttpRequestMessage(metodo, ruta);
            if (cuerpo is not null)
            {
                peticion.Content = JsonContent.Create(cuerpo);
            }

            using var respuestaHttp = await _http.SendAsync(peticion, cancellationToken);
            var respuesta = await respuestaHttp.Content.ReadFromJsonAsync<Respuesta<T>>(cancellationToken);

            return respuesta ?? Error<T>(502, "La API devolvio una respuesta vacia.");
        }
        catch (Exception ex) when (ex is HttpRequestException or System.Text.Json.JsonException or TaskCanceledException)
        {
            return Error<T>(503, "No se pudo conectar con la API. Verifique que este iniciada.");
        }
    }

    private static Respuesta<T> Error<T>(int codigo, string mensaje)
    {
        return new Respuesta<T> { EsCorrecto = false, Codigo = codigo, Mensaje = mensaje };
    }
}
