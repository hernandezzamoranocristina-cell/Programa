// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using CalculadoraUnimexN.Views;

namespace CalculadoraUnimexN;
public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(DashboardPage),
            typeof(DashboardPage));

        Routing.RegisterRoute(
            nameof(RegistroPage),
            typeof(RegistroPage));

        Routing.RegisterRoute(
            nameof(MateriasPage),
            typeof(MateriasPage));

        Routing.RegisterRoute(
            nameof(CalificacionesPage),
            typeof(CalificacionesPage));
    }
}