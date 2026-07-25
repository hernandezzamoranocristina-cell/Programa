using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraUnimexN.Services;

public static class SesionUsuario
{
    public static int IdUsuario { get; set; }

    public static string Usuario { get; set; } = string.Empty;

    public static string Nombre { get; set; } = string.Empty;

    public static string Email { get; set; } = string.Empty;
}