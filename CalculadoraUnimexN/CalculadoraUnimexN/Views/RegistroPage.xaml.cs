// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using CalculadoraUnimexN.Models;
using CalculadoraUnimexN.Services;

namespace CalculadoraUnimexN.Views;

public partial class RegistroPage : ContentPage
{
    private readonly ApiService _apiService;

    public RegistroPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    private async void OnRegistrarmeClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
            string.IsNullOrWhiteSpace(ApellidoPaternoEntry.Text) ||
            string.IsNullOrWhiteSpace(CorreoEntry.Text) ||
            string.IsNullOrWhiteSpace(ContrasenaEntry.Text) ||
            string.IsNullOrWhiteSpace(ConfirmarContrasenaEntry.Text))
        {
            await DisplayAlertAsync(
                "Campos incompletos",
                "Completa todos los campos obligatorios.",
                "Aceptar");

            return;
        }

        if (ContrasenaEntry.Text != ConfirmarContrasenaEntry.Text)
        {
            await DisplayAlertAsync(
                "Contraseñas diferentes",
                "Las contraseñas no coinciden.",
                "Aceptar");

            return;
        }

        var usuario = new UsuarioCrearDto
        {
            Usuario = CorreoEntry.Text.Trim(),
            Email = CorreoEntry.Text.Trim(),
            Password = ContrasenaEntry.Text,
            Nombre = NombreEntry.Text.Trim(),
            ApellidoPaterno = ApellidoPaternoEntry.Text.Trim(),
            ApellidoMaterno = ApellidoMaternoEntry.Text?.Trim(),
            Carrera = "Sin especificar",
            CuatrimestreActual = 1
        };

        string resultado =
            await _apiService.RegistrarUsuarioAsync(usuario);

        if (resultado == "OK")
        {
            await DisplayAlertAsync(
                "Registro exitoso",
                "Tu cuenta fue creada correctamente.",
                "Aceptar");

            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlertAsync(
                "Error",
                resultado,
               "Aceptar");
        }
    }
}