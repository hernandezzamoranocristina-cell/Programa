using System;
using System.Data;
using System.Data.SqlClient;

namespace InventarioDataSet
{
    class Program
    {
        static void Main(string[] args)
        {
            string conexion = @"Server=CRISTIHERNANDEZ;
Database=InventarioDB;
Trusted_Connection=True;
TrustServerCertificate=True;";

            string consulta = "SELECT * FROM Productos";

            DataSet ds = new DataSet();

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    SqlDataAdapter da =
                        new SqlDataAdapter(consulta, cn);

                    da.Fill(ds, "Productos");

                    Console.WriteLine("=== DATOS ORIGINALES ===");

                    MostrarDatos(ds);

                    InsertarProducto(ds);

                    SqlCommandBuilder cb =
                        new SqlCommandBuilder(da);

                    da.Update(ds, "Productos");

                    Console.WriteLine("\n=== DATOS ACTUALIZADOS ===");

                    ds.Tables["Productos"].Clear();

                    da.Fill(ds, "Productos");

                    MostrarDatos(ds);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:");
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }

        static void MostrarDatos(DataSet ds)
        {
            foreach (DataRow fila in ds.Tables["Productos"].Rows)
            {
                Console.WriteLine(
                    $"ID: {fila["Id"]} | " +
                    $"Nombre: {fila["Nombre"]} | " +
                    $"Precio: {fila["Precio"]} | " +
                    $"Cantidad: {fila["Cantidad"]}"
                );
            }
        }

        static void InsertarProducto(DataSet ds)
        {
            DataTable tabla = ds.Tables["Productos"];

            Console.WriteLine("\n=== NUEVO PRODUCTO ===");

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese precio: ");
            decimal precio = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Ingrese cantidad: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            DataRow nuevaFila = tabla.NewRow();

            nuevaFila["Nombre"] = nombre;
            nuevaFila["Precio"] = precio;
            nuevaFila["Cantidad"] = cantidad;

            tabla.Rows.Add(nuevaFila);

            Console.WriteLine("\nProducto agregado correctamente.");
        }
    }
}