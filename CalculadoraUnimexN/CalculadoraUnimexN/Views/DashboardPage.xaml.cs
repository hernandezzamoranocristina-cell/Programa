// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using CalculadoraUnimexN.Models;
using CalculadoraUnimexN.Services;
using LoginMvcMariaDb.Models;

namespace CalculadoraUnimexN.Views;

public partial class DashboardPage : ContentPage
{
    private readonly ApiService _apiService;

    public DashboardPage()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        NombreUsuarioLabel.Text =
            SesionUsuario.Nombre;

        await CargarEstadoBeca();
    }

    private async Task CargarEstadoBeca()
    {
        List<Calificacion> calificaciones =
            await _apiService.ObtenerCalificacionesAsync(
                SesionUsuario.IdUsuario);

        if (calificaciones.Count == 0)
        {
            EstadoBecaLabel.Text =
                "⚪ SIN CALIFICACIONES";

            EstadoBecaLabel.TextColor =
                Color.FromArgb("#667085");

            PromedioLayout.IsVisible = false;

            return;
        }

        decimal promedio =
            calificaciones.Average(
                c => c.CALIFICACION_FINAL);

        promedio =
            Math.Round(promedio, 2);

        PromedioLabel.Text =
            $"{promedio:F2} / 10.00";

        PromedioLayout.IsVisible = true;

        if (promedio >= 8)
        {
            EstadoBecaLabel.Text =
                "🟢 CONSERVA LA BECA";

            EstadoBecaLabel.TextColor =
                Color.FromArgb("#15803D");
        }
        else
        {
            EstadoBecaLabel.Text =
                "🟠 BECA EN RIESGO";

            EstadoBecaLabel.TextColor =
                Color.FromArgb("#D97706");
        }
    }

    private async void OnMateriasClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(MateriasPage));
    }

    private async void OnCalificacionesClicked(
        object? sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(CalificacionesPage));
    }
}