// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using CalculadoraUnimexN.Models;
using CalculadoraUnimexN.Services;
using LoginMvcMariaDb.Models;

namespace CalculadoraUnimexN.Views;

public partial class MateriasPage : ContentPage
{
    private readonly ApiService _apiService;

    private bool _modoEdicion = false;
    private int _idMateriaEditar = 0;

    public MateriasPage()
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
        List<Materia> materias =
            await _apiService.ObtenerMateriasAsync(
                SesionUsuario.IdUsuario);

        List<Calificacion> calificaciones =
            await _apiService.ObtenerCalificacionesAsync(
                SesionUsuario.IdUsuario);

        foreach (Materia materia in materias)
        {
            Calificacion? calificacion =
                calificaciones
                    .Where(c =>
                        c.ID_MATERIA == materia.ID_MATERIA)
                    .OrderByDescending(c =>
                        c.ID_CALIFICACION)
                    .FirstOrDefault();

            if (calificacion != null)
            {
                materia.TieneCalificacion = true;

                materia.CalificacionFinal =
                    calificacion.CALIFICACION_FINAL;
            }
            else
            {
                materia.TieneCalificacion = false;

                materia.CalificacionFinal = 0;
            }
        }

        MateriasCollection.ItemsSource = materias;
    }

    private async void OnAgregarMateriaClicked(
        object? sender,
        EventArgs e)
    {
        string nombre =
            MateriaEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync(
                "Aviso",
                "Escribe el nombre de la materia.",
                "Aceptar");

            return;
        }

        if (CuatrimestrePicker.SelectedIndex == -1)
        {
            await DisplayAlertAsync(
                "Aviso",
                "Selecciona el cuatrimestre.",
                "Aceptar");

            return;
        }

        byte cuatrimestre =
            byte.Parse(
                CuatrimestrePicker.SelectedItem!
                    .ToString()!
            );

        Materia materia = new Materia
        {
            ID_MATERIA = _idMateriaEditar,
            ID_USUARIO = SesionUsuario.IdUsuario,
            NombreMateria = nombre,
            Cuatrimestre = cuatrimestre
        };

        string resultado;

        if (_modoEdicion)
        {
            resultado =
                await _apiService.ActualizarMateriaAsync(
                    _idMateriaEditar,
                    materia);
        }
        else
        {
            resultado =
                await _apiService.RegistrarMateriaAsync(
                    materia);
        }

        if (resultado != "OK")
        {
            await DisplayAlertAsync(
                "Error",
                resultado,
                "Aceptar");

            return;
        }

        string mensaje =
            _modoEdicion
                ? "Materia actualizada correctamente."
                : "Materia registrada correctamente.";

        await DisplayAlertAsync(
            "Correcto",
            mensaje,
            "Aceptar");

        LimpiarFormulario();

        await CargarMaterias();
    }

    private void OnEditarMateriaClicked(
        object? sender,
        EventArgs e)
    {
        if (sender is not Button boton)
        {
            return;
        }

        if (boton.CommandParameter is not Materia materia)
        {
            return;
        }

        _modoEdicion = true;

        _idMateriaEditar =
            materia.ID_MATERIA;

        MateriaEntry.Text =
            materia.NombreMateria;

        CuatrimestrePicker.SelectedIndex =
            materia.Cuatrimestre - 1;

        GuardarMateriaButton.Text =
            "GUARDAR CAMBIOS";

        GuardarMateriaButton.BackgroundColor =
            Color.FromArgb("#D97706");
    }

    private async void OnEliminarMateriaClicked(
        object? sender,
        EventArgs e)
    {
        if (sender is not Button boton)
        {
            return;
        }

        if (boton.CommandParameter is not Materia materia)
        {
            return;
        }

        bool confirmar =
            await DisplayAlertAsync(
                "Eliminar materia",
                $"¿Deseas eliminar la materia {materia.NombreMateria}?",
                "Sí",
                "No");

        if (!confirmar)
        {
            return;
        }

        string resultado =
            await _apiService.EliminarMateriaAsync(
                materia.ID_MATERIA);

        if (resultado != "OK")
        {
            await DisplayAlertAsync(
                "Error",
                resultado,
                "Aceptar");

            return;
        }

        await DisplayAlertAsync(
            "Correcto",
            "Materia eliminada correctamente.",
            "Aceptar");

        if (_idMateriaEditar ==
            materia.ID_MATERIA)
        {
            LimpiarFormulario();
        }

        await CargarMaterias();
    }

    private void LimpiarFormulario()
    {
        MateriaEntry.Text =
            string.Empty;

        CuatrimestrePicker.SelectedIndex =
            -1;

        _modoEdicion = false;

        _idMateriaEditar = 0;

        GuardarMateriaButton.Text =
            "AGREGAR MATERIA";

        GuardarMateriaButton.BackgroundColor =
            Color.FromArgb("#1E3A5F");
    }
}