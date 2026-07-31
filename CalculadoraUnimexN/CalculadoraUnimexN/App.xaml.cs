// =====================================================
// Autor: Cristina Hernandez Zamorano
// Fecha: 30/07/2026
// =====================================================
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraUnimexN
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}