using Proyecto_Final_Menu.Seccion_3._15._Tienda_Videojuegos;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlTiendaVideojuegos
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       SISTEMA DE TIENDA DE VIDEOJUEGOS       ");
            Console.WriteLine("==============================================");

            int cantJuegos = Validación.LeerEntero("¿Cuántos videojuegos tiene el catálogo?: ", 1, 50);
            Videojuego[] catalogo = new Videojuego[cantJuegos];

            for (int i = 0; i < cantJuegos; i++)
            {
                Console.WriteLine($"\n--- Videojuego #{i + 1} ---");
                string titulo  = Validación.LeerCadena("Título: ");
                string consola = Validación.LeerCadena("Consola (PS5/Xbox/Switch/PC...): ");
                double precio  = Validación.LeerDecimal("Precio: $", 0.01, 99999.0);
                int stock      = Validación.LeerEntero("Stock disponible: ", 0, 9999);
                catalogo[i] = new Videojuego(titulo, consola, precio, stock);
            }

            Venta venta = new Venta(cantJuegos * 10);
            string opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("            CATALOGO DE VIDEOJUEGOS           ");
                Console.WriteLine("==============================================");

                for (int i = 0; i < catalogo.Length; i++)
                {
                    Console.WriteLine($"  [{i + 1}] {catalogo[i].GetInfo()}");
                }

                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("  [C] Comprar videojuego");
                Console.WriteLine("  [0] Finalizar compra");
                Console.WriteLine("==============================================");
                Console.Write("Selecciona una opción: ");
                opcion = Console.ReadLine()!.ToUpper();

                if (opcion == "C")
                {
                    int idx = Validación.LeerEntero("Número del videojuego a comprar: ", 1, cantJuegos) - 1;

                    if (catalogo[idx].GetStock() == 0)
                    {
                        Console.WriteLine($"   '{catalogo[idx].GetTitulo()}' está agotado.");
                        Console.ReadKey();
                        continue;
                    }

                    int cantidad = Validación.LeerEntero("¿Cuántas unidades?: ", 1, catalogo[idx].GetStock());
                    string resultado = catalogo[idx].ReducirStock(cantidad);
                    Console.WriteLine($"\n  {resultado}");

                    if (resultado.StartsWith("Stock reducido"))
                    {
                        venta.AgregarItem(catalogo[idx], cantidad);
                        Console.WriteLine($" Agregado a tu compra.");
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
            Console.WriteLine("         RESUMEN FINAL DE COMPRA              ");
            Console.WriteLine("==============================================");

            if (venta.GetTotalItems() == 0)
            {
                Console.WriteLine("  No se agregó ningún videojuego a la compra.");
            }
            else
            {
                Console.WriteLine(venta.GetInfo());
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
