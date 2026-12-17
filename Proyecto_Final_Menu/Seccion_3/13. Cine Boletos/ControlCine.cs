using Proyecto_Final_Menu.Seccion_3._13._Cine_Boletos;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlCine
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       SISTEMA DE CINE Y BOLETOS              ");
            Console.WriteLine("==============================================");

            int cantPeliculas = Validación.LeerEntero("¿Cuántas películas hay en cartelera?: ", 1, 20);
            Pelicula[] peliculas = new Pelicula[cantPeliculas];

            for (int i = 0; i < cantPeliculas; i++)
            {
                Console.WriteLine($"\n--- Película #{i + 1} ---");
                string titulo = Validación.LeerCadena("Título: ");
                string clasificacion = Validación.LeerCadena("Clasificación (AA/A/B/B15/C): ");
                int asientos = Validación.LeerEntero("Asientos disponibles: ", 1, 500);
                peliculas[i] = new Pelicula(titulo, clasificacion, asientos);
            }

            Boleto[] boletosVendidos = new Boleto[100];
            int totalVentas = 0;

            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("              CARTELERA DEL CINE              ");
                Console.WriteLine("==============================================");

                for (int i = 0; i < peliculas.Length; i++)
                {
                    Console.WriteLine($"  [{i + 1}] {peliculas[i].GetInfo()}");
                }

                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("  [C] Comprar boletos");
                Console.WriteLine("  [0] Salir al menú");
                Console.WriteLine("==============================================");
                Console.Write("Selecciona una opción: ");
                opcion = Console.ReadLine()!.ToUpper();

                if (opcion == "C")
                {
                    int idx = Validación.LeerEntero("Número de película a comprar: ", 1, cantPeliculas) - 1;

                    if (peliculas[idx].GetAsientosDisponibles() == 0)
                    {
                        Console.WriteLine("  No hay asientos disponibles para esa película.");
                        Console.ReadKey();
                        continue;
                    }

                    int cantidad = Validación.LeerEntero("¿Cuántos boletos deseas comprar?: ", 1, 50);

                    Boleto b = new Boleto(peliculas[idx], cantidad);
                    string resultado = b.VenderBoletos();
                    Console.WriteLine($"\n   {resultado}");

                    if (resultado.StartsWith("Venta exitosa"))
                    {
                        Console.WriteLine($"  {b.GetInfo()}");
                        boletosVendidos[totalVentas] = b;
                        totalVentas++;
                    }
                    Console.ReadKey();
                }
                else if (opcion != "0")
                {
                    Console.WriteLine("\nOpción no válida.");
                    Console.ReadKey();
                }

            } while (opcion != "0");

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("         RESUMEN FINAL DE VENTAS              ");
            Console.WriteLine("==============================================");

            if (totalVentas == 0)
            {
                Console.WriteLine("  No se realizó ninguna venta.");
            }
            else
            {
                double totalGeneral = 0;
                for (int i = 0; i < totalVentas; i++)
                {
                    Console.WriteLine($"  {i + 1}. {boletosVendidos[i].GetInfo()}");
                    totalGeneral += boletosVendidos[i].CalcularTotal();
                }
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"  TOTAL RECAUDADO: ${totalGeneral:F2}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
