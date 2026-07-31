// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using CalculadoraUnimexN.Models;
using CalculadoraUnimexN.Services;
using LoginMvcMariaDb.Models;
using System.Globalization;

namespace CalculadoraUnimexN.Views;

public partial class CalificacionesPage : ContentPage
{
    private readonly ApiService _apiService;

    private List<Materia> _materias = new();

    public CalificacionesPage()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarMaterias();
    }

    private async Task CargarMaterias()
    {
        _materias = await _apiService.ObtenerMateriasAsync(
            SesionUsuario.IdUsuario);

        MateriaPicker.ItemsSource = _materias;

        MateriaPicker.ItemDisplayBinding =
            new Binding(nameof(Materia.NombreMateria));
    }

    private async void OnGuardarClicked(
        object? sender,
        EventArgs e)
    {
        if (MateriaPicker.SelectedItem is not Materia materia)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Selecciona una materia.",
                "Aceptar");

            return;
        }

        if (!decimal.TryParse(
                Parcial1Entry.Text,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal parcial1))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Escribe correctamente el Parcial 1.",
                "Aceptar");

            return;
        }

        if (!decimal.TryParse(
                Parcial2Entry.Text,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal parcial2))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Escribe correctamente el Parcial 2.",
                "Aceptar");

            return;
        }

        if (!byte.TryParse(
                AciertosEntry.Text,
                out byte aciertos))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Escribe correctamente los aciertos.",
                "Aceptar");

            return;
        }

        if (parcial1 < 0 || parcial1 > 10)
        {
            await DisplayAlertAsync(
                "Aviso",
                "El Parcial 1 debe estar entre 0 y 10.",
                "Aceptar");

            return;
        }

        if (parcial2 < 0 || parcial2 > 10)
        {
            await DisplayAlertAsync(
                "Aviso",
                "El Parcial 2 debe estar entre 0 y 10.",
                "Aceptar");

            return;
        }

        if (aciertos > 30)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Los aciertos deben estar entre 0 y 30.",
                "Aceptar");

            return;
        }

        decimal calificacionExamen =
            aciertos / 3m;

        decimal calificacionFinal =
            (parcial1 * 0.20m)
            + (parcial2 * 0.20m)
            + (calificacionExamen * 0.60m);

        calificacionExamen =
            Math.Round(calificacionExamen, 2);

        calificacionFinal =
            Math.Round(calificacionFinal, 2);

        Calificacion calificacion = new Calificacion
        {
            ID_USUARIO = SesionUsuario.IdUsuario,
            ID_MATERIA = materia.ID_MATERIA,
            PARCIAL_1 = parcial1,
            PARCIAL_2 = parcial2,
            ACIERTOS_EXAMEN = aciertos,
            CALIFICACION_FINAL = calificacionFinal,
            FECHA_REGISTRO = DateTime.Now
        };

        Calificacion? existente =
            await _apiService.ObtenerCalificacionPorMateriaAsync(
                SesionUsuario.IdUsuario,
                materia.ID_MATERIA);

        string resultado;
        string mensaje;

        if (existente == null)
        {
            resultado =
                await _apiService.RegistrarCalificacionAsync(
                    calificacion);

            mensaje =
                "Calificación guardada correctamente.";
        }
        else
        {
            calificacion.ID_CALIFICACION =
                existente.ID_CALIFICACION;

            resultado =
                await _apiService.ActualizarCalificacionAsync(
                    existente.ID_CALIFICACION,
                    calificacion);

            mensaje =
                "Calificación actualizada correctamente.";
        }

        if (resultado != "OK")
        {
            await DisplayAlertAsync(
                "Error",
                resultado,
                "Aceptar");

            return;
        }

        string estado =
            calificacionFinal >= 6
                ? "APROBADA"
                : "NO APROBADA";

        ResultadoLabel.Text =
            $"Materia: {materia.NombreMateria}\n" +
            $"Calificación del examen: {calificacionExamen:F2}\n" +
            $"Calificación final: {calificacionFinal:F2}\n" +
            $"Estado: {estado}";

        await DisplayAlertAsync(
            "Correcto",
            mensaje,
            "Aceptar");
    }
}