// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using CalculadoraUnimexN.Models;
using CalculadoraUnimexN.Services;

namespace CalculadoraUnimexN.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    private async void OnIniciarSesionClicked(
        object? sender,
        EventArgs e)
    {
        string usuarioOEmail =
            CorreoEntry.Text?.Trim() ?? string.Empty;

        string password =
            ContrasenaEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(usuarioOEmail) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Escribe tu usuario o correo y contraseña.",
                "Aceptar");

            return;
        }

        LoginRequest login = new LoginRequest
        {
            UsuarioOEmail = usuarioOEmail,
            Password = password
        };

        LoginResponse? resultado =
            await _apiService.LoginAsync(login);

        if (resultado == null)
        {
            await DisplayAlertAsync(
                "Error",
                "No se recibió respuesta del servidor.",
                "Aceptar");

            return;
        }

        if (!resultado.Exito)
        {
            await DisplayAlertAsync(
                "Inicio de sesión",
                resultado.Mensaje,
                "Aceptar");

            return;
        }

        if (!resultado.IdUsuario.HasValue)
        {
            await DisplayAlertAsync(
                "Error",
                "El servidor no devolvió el identificador del usuario.",
                "Aceptar");

            return;
        }

        SesionUsuario.IdUsuario =
            resultado.IdUsuario.Value;

        SesionUsuario.Usuario =
            resultado.Usuario;

        SesionUsuario.Nombre =
            resultado.Nombre;

        SesionUsuario.Email =
            resultado.Email;

        await DisplayAlertAsync(
            "Bienvenida",
            $"Hola, {SesionUsuario.Nombre}",
            "Aceptar");

        await Shell.Current.GoToAsync(
            nameof(DashboardPage));
    }

    private async void OnCrearCuentaClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(RegistroPage));
    }
}