using Proyecto_Final_Menu.Seccion_3._14._Hospital_Pacientes;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlHospital
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("      SISTEMA DE HOSPITAL Y PACIENTES         ");
            Console.WriteLine("==============================================");

            int cantidad = Validación.LeerEntero("¿Cuántos pacientes deseas registrar?: ", 1, 100);
            Paciente[] pacientes = new Paciente[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Datos del Paciente #{i + 1} ---");
                string nombre      = Validación.LeerCadenaSoloLetras("Nombre: ");
                int edad           = Validación.LeerEntero("Edad: ", 0, 120);
                string expediente  = Validación.LeerCadena("Número de expediente: ");
                string diagnostico = Validación.LeerCadena("Diagnóstico: ");
                pacientes[i] = new Paciente(nombre, edad, expediente, diagnostico);
            }

            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("              MENÚ HOSPITAL                   ");
                Console.WriteLine("==============================================");
                Console.WriteLine("  [1] Ver todos los pacientes");
                Console.WriteLine("  [2] Ver solo mayores de edad");
                Console.WriteLine("  [3] Buscar paciente por expediente");
                Console.WriteLine("  [0] Volver al menú");
                Console.WriteLine("==============================================");
                opcion = Validación.LeerCadena("Selecciona una opción: ");

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("=== TODOS LOS PACIENTES ===");
                        for (int i = 0; i < pacientes.Length; i++)
                        {
                            Console.WriteLine($"\n  {i + 1}. {pacientes[i].GetInfo()}");
                            Console.WriteLine("  ----------------------------------------------");
                        }
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("=== PACIENTES MAYORES DE EDAD ===");
                        bool hayMayores = false;
                        for (int i = 0; i < pacientes.Length; i++)
                        {
                            if (pacientes[i].EsMayorEdad())
                            {
                                Console.WriteLine($"\n  {pacientes[i].GetInfo()}");
                                Console.WriteLine("  ----------------------------------------------");
                                hayMayores = true;
                            }
                        }
                        if (!hayMayores)
                            Console.WriteLine("  No hay pacientes mayores de edad registrados.");
                        Console.ReadKey();
                        break;

                    case "3":
                        string buscar = Validación.LeerCadena("Ingresa el número de expediente: ");
                        bool encontrado = false;
                        for (int i = 0; i < pacientes.Length; i++)
                        {
                            if (pacientes[i].GetNumeroExpediente() == buscar)
                            {
                                Console.WriteLine($"\n  Paciente encontrado:");
                                Console.WriteLine($"  {pacientes[i].GetInfo()}");
                                encontrado = true;
                                break;
                            }
                        }
                        if (!encontrado)
                            Console.WriteLine("  No se encontró ningún paciente con ese expediente.");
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
