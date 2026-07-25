using CalculadoraUnimexN.Config;
using CalculadoraUnimexN.Models;
using LoginMvcMariaDb.Models;
using System.Net.Http.Json;

namespace CalculadoraUnimexN.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiSettings.BaseUrl)
        };
    }

    public async Task<string> RegistrarUsuarioAsync(
        UsuarioCrearDto usuario)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.PostAsJsonAsync(
                    "/api/calculadora_unimex/Usuarios",
                    usuario);

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest login)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.PostAsJsonAsync(
                    "/api/calculadora_unimex/auth/login",
                    login);

            if (!respuesta.IsSuccessStatusCode)
            {
                return new LoginResponse
                {
                    Exito = false,
                    Mensaje =
                        await respuesta.Content.ReadAsStringAsync()
                };
            }

            return await respuesta.Content
                .ReadFromJsonAsync<LoginResponse>();
        }
        catch (Exception ex)
        {
            return new LoginResponse
            {
                Exito = false,
                Mensaje = ex.Message
            };
        }
    }

    public async Task<List<Materia>> ObtenerMateriasAsync(
        int idUsuario)
    {
        try
        {
            List<Materia>? materias =
                await _httpClient.GetFromJsonAsync<List<Materia>>(
                    $"/api/calculadora_unimex/Materias/{idUsuario}");

            return materias ?? new List<Materia>();
        }
        catch
        {
            return new List<Materia>();
        }
    }

    public async Task<string> RegistrarMateriaAsync(
        Materia materia)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.PostAsJsonAsync(
                    "/api/calculadora_unimex/Materias",
                    materia);

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<string> ActualizarMateriaAsync(
        int idMateria,
        Materia materia)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.PutAsJsonAsync(
                    $"/api/calculadora_unimex/Materias/{idMateria}",
                    materia);

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<string> EliminarMateriaAsync(
        int idMateria)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.DeleteAsync(
                    $"/api/calculadora_unimex/Materias/{idMateria}");

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<List<Calificacion>> ObtenerCalificacionesAsync(
        int idUsuario)
    {
        try
        {
            List<Calificacion>? calificaciones =
                await _httpClient.GetFromJsonAsync<List<Calificacion>>(
                    $"/api/calculadora_unimex/Calificaciones/{idUsuario}");

            return calificaciones ?? new List<Calificacion>();
        }
        catch
        {
            return new List<Calificacion>();
        }
    }

    public async Task<Calificacion?> ObtenerCalificacionPorMateriaAsync(
        int idUsuario,
        int idMateria)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<Calificacion>(
                $"/api/calculadora_unimex/Calificaciones/{idUsuario}/{idMateria}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<string> RegistrarCalificacionAsync(
        Calificacion calificacion)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.PostAsJsonAsync(
                    "/api/calculadora_unimex/Calificaciones",
                    calificacion);

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<string> ActualizarCalificacionAsync(
        int idCalificacion,
        Calificacion calificacion)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.PutAsJsonAsync(
                    $"/api/calculadora_unimex/Calificaciones/{idCalificacion}",
                    calificacion);

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<string> EliminarCalificacionAsync(
        int idCalificacion)
    {
        try
        {
            HttpResponseMessage respuesta =
                await _httpClient.DeleteAsync(
                    $"/api/calculadora_unimex/Calificaciones/{idCalificacion}");

            if (respuesta.IsSuccessStatusCode)
            {
                return "OK";
            }

            string contenido =
                await respuesta.Content.ReadAsStringAsync();

            return $"HTTP {(int)respuesta.StatusCode}: {contenido}";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
}