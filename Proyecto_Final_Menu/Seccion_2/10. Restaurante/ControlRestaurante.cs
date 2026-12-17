using Proyecto_Final_Menu.Seccion_2._10._Restaurante;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlRestaurante
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       SISTEMA DE PEDIDOS DE RESTAURANTE      ");
            Console.WriteLine("==============================================");

            int cantPlatillos = Validación.LeerEntero("¿Cuántos platillos tiene el menú?: ", 1, 50);
            Platillo[] menu = new Platillo[cantPlatillos];

            for (int i = 0; i < cantPlatillos; i++)
            {
                Console.WriteLine($"\n--- Platillo #{i + 1} ---");
                string nombre = Validación.LeerCadena("Nombre del platillo: ");
                double precio = Validación.LeerDecimal("Precio: $", 0.01, 99999.0);
                menu[i] = new Platillo(nombre, precio);
            }

            int cantPedidos = Validación.LeerEntero("\n¿Cuántos pedidos deseas crear?: ", 1, 20);
            Pedido[] pedidos = new Pedido[cantPedidos];

            for (int p = 0; p < cantPedidos; p++)
            {
                Console.Clear();
                Console.WriteLine($"\n========== PEDIDO #{p + 1} ==========");
                Console.WriteLine("Platillos disponibles en el menú:");

                for (int m = 0; m < menu.Length; m++)
                {
                    Console.WriteLine($"  [{m + 1}] {menu[m].GetInfo()}");
                }

                int cantSeleccion = Validación.LeerEntero("¿Cuántos platillos deseas agregar al pedido?: ", 1, cantPlatillos * 2);
                pedidos[p] = new Pedido(cantSeleccion);

                for (int s = 0; s < cantSeleccion; s++)
                {
                    int idx = Validación.LeerEntero($"  Número del platillo #{s + 1}: ", 1, cantPlatillos) - 1;
                    string resultado = pedidos[p].AgregarPlatillo(menu[idx]);
                    Console.WriteLine($"  → {resultado}");
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("            TICKETS FINALES DE PEDIDOS        ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < pedidos.Length; i++)
            {
                Console.WriteLine($"\n  PEDIDO #{i + 1}");
                Console.WriteLine(pedidos[i].GetInfo());
                Console.WriteLine();
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
