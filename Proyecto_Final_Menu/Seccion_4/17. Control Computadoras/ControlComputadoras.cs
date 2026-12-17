using Proyecto_Final_Menu.Seccion_4._17._Control_Computadoras;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlComputadoras
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("     SISTEMA DE CONTROL DE COMPUTADORAS       ");
            Console.WriteLine("==============================================");

            int cantidad = Validación.LeerEntero("¿Cuántas computadoras tiene el laboratorio?: ", 1, 50);
            Computadora[] laboratorio = new Computadora[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Computadora #{i + 1} ---");
                string marca      = Validación.LeerCadena("Marca: ");
                string procesador = Validación.LeerCadena("Procesador (ej. Intel i5): ");
                int ram           = Validación.LeerEntero("Memoria RAM (GB): ", 1, 512);
                laboratorio[i] = new Computadora(marca, procesador, ram, true);
            }

            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("            LABORATORIO DE COMPUTO       ");
                Console.WriteLine("==============================================");
                Console.WriteLine("  [1] Ver todas las computadoras");
                Console.WriteLine("  [2] Ver computadoras disponibles");
                Console.WriteLine("  [3] Prestar computadora");
                Console.WriteLine("  [4] Liberar computadora");
                Console.WriteLine("  [0] Volver al menú");
                Console.WriteLine("==============================================");
                opcion = Validación.LeerCadena("Selecciona una opción: ");

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("=== TODAS LAS COMPUTADORAS ===");
                        for (int i = 0; i < laboratorio.Length; i++)
                        {
                            Console.WriteLine($"  [{i + 1}] {laboratorio[i].GetInfo()}");
                        }
                        Console.ReadKey();
                        break;

                    case "2":

                        Console.Clear();
                        Console.WriteLine("=== COMPUTADORAS DISPONIBLES ===");
                        bool hayDisponibles = false;
                        for (int i = 0; i < laboratorio.Length; i++)
                        {
                            if (laboratorio[i].GetDisponible())
                            {
                                Console.WriteLine($"  [{i + 1}] {laboratorio[i].GetInfo()}");
                                hayDisponibles = true;
                            }
                        }
                        if (!hayDisponibles)
                        {
                            Console.WriteLine("  No hay computadoras disponibles en este momento.");
                        }
                        Console.ReadKey();
                        break;

                    case "3":

                        int idxPrestar = Validación.LeerEntero("Número de computadora a prestar: ", 1, cantidad) - 1;
                        if (!laboratorio[idxPrestar].GetDisponible())
                        {
                            Console.WriteLine(" Esa computadora ya está en uso.");
                        }
                        else
                        {
                            string usuario = Validación.LeerCadenaSoloLetras("Nombre del usuario: ");
                            Console.WriteLine($"  {laboratorio[idxPrestar].Asignar(usuario)}");
                        }
                        Console.ReadKey();
                        break;

                    case "4":

                        int idxLiberar = Validación.LeerEntero("Número de computadora a liberar: ", 1, cantidad) - 1;
                        Console.WriteLine($" {laboratorio[idxLiberar].Liberar()}");
                        Console.ReadKey();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intenta de nuevo.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != "0");
        }
    }
}
