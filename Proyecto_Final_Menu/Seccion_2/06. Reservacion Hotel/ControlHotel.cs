using Proyecto_Final_Menu.Seccion_2._6._Reservacion_Hotel;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlHotel
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       SISTEMA DE RESERVACIÓN DE HOTEL        ");
            Console.WriteLine("==============================================");

            int cantHabitaciones = Validación.LeerEntero("¿Cuántas habitaciones deseas registrar?: ", 1, 50);
            Habitacion[] habitaciones = new Habitacion[cantHabitaciones];

            for (int i = 0; i < cantHabitaciones; i++)
            {
                Console.WriteLine($"\n--- Datos de la Habitación #{i + 1} ---");
                int numero = Validación.LeerEntero("Número de habitación: ", 1, 9999);
                string tipo = Validación.LeerCadena("Tipo (Sencilla/Doble/Suite): ");
                double precio = Validación.LeerDecimal("Precio por noche: $", 1.0, 99999.0);
                habitaciones[i] = new Habitacion(numero, tipo, precio, true);
            }

            Reservacion[] reservaciones = new Reservacion[cantHabitaciones];
            int totalReservaciones = 0;

            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("           HABITACIONES DISPONIBLES           ");
                Console.WriteLine("==============================================");

                bool hayDisponibles = false;
                for (int i = 0; i < habitaciones.Length; i++)
                {
                    if (habitaciones[i].GetDisponible())
                    {
                        Console.WriteLine($"  [{i + 1}] {habitaciones[i].GetInfo()}");
                        hayDisponibles = true;
                    }
                }

                if (!hayDisponibles)
                    Console.WriteLine("  No hay habitaciones disponibles.");

                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("  [R] Realizar reservación");
                Console.WriteLine("  [0] Salir al menú");
                Console.WriteLine("==============================================");
                Console.Write("Selecciona una opción: ");
                opcion = Console.ReadLine()!.ToUpper();

                if (opcion == "R" && hayDisponibles)
                {
                    int indice = Validación.LeerEntero("Número de opción de habitación a reservar: ", 1, cantHabitaciones) - 1;

                    if (!habitaciones[indice].GetDisponible())
                    {
                        Console.WriteLine("Esa habitación ya está ocupada. Elige otra.");
                        Console.ReadKey();
                        continue;
                    }

                    string cliente = Validación.LeerCadenaSoloLetras("Nombre del cliente: ");
                    int dias = Validación.LeerEntero("Días de hospedaje: ", 1, 365);

                    Reservacion res = new Reservacion(cliente, dias, habitaciones[indice]);
                    string mensaje = res.RealizarReservacion();
                    Console.WriteLine(mensaje);

                    reservaciones[totalReservaciones] = res;
                    totalReservaciones++;
                    Console.ReadKey();
                }
                else if (opcion == "R" && !hayDisponibles)
                {
                    Console.WriteLine("No hay habitaciones disponibles para reservar.");
                    Console.ReadKey();
                }

            } while (opcion != "0");

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("         RESUMEN FINAL DE RESERVACIONES       ");
            Console.WriteLine("==============================================");

            if (totalReservaciones == 0)
            {
                Console.WriteLine("  No se realizó ninguna reservación.");
            }
            else
            {
                for (int i = 0; i < totalReservaciones; i++)
                {
                    Console.WriteLine($"  {i + 1}. {reservaciones[i].GetInfo()}");
                    Console.WriteLine("  ----------------------------------------------");
                }
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
