using Proyecto_Final_Menu.Seccion_4._20._Veterinaria;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlVeterinaria
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("      SISTEMA INTEGRAL DE VETERINARIA         ");
            Console.WriteLine("==============================================");

            int cantAnimales = Validación.LeerEntero("¿Cuántas mascotas deseas registrar?: ", 1, 50);
            Animal[] animales  = new Animal[cantAnimales];
            int[]    tipos     = new int[cantAnimales];

            for (int i = 0; i < cantAnimales; i++)
            {
                Console.WriteLine($"\n--- Mascota #{i + 1} ---");
                Console.WriteLine("  Tipo:");
                Console.WriteLine("  [1] Perro");
                Console.WriteLine("  [2] Gato");
                int tipo = Validación.LeerEntero("  Selecciona: ", 1, 2);

                string nombre = Validación.LeerCadenaSoloLetras("  Nombre: ");
                int edad      = Validación.LeerEntero("  Edad (años): ", 0, 30);

                tipos[i] = tipo;

                switch (tipo)
                {
                    case 1:
                        string raza = Validación.LeerCadenaSoloLetras("  Raza: ");
                        animales[i] = new Perro(nombre, edad, raza);
                        break;
                    case 2:
                        string color = Validación.LeerCadenaSoloLetras("  Color: ");
                        animales[i] = new Gato(nombre, edad, color);
                        break;
                }
            }

            Cita[] citas     = new Cita[cantAnimales * 5];
            int totalCitas   = 0;

            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("          MENU DE VETERINARIA                 ");
                Console.WriteLine("==============================================");
                Console.WriteLine("  [1] Ver mascotas registradas");
                Console.WriteLine("  [2] Crear nueva cita");
                Console.WriteLine("  [3] Ver todas las citas y costos");
                Console.WriteLine("  [0] Volver al menú");
                Console.WriteLine("==============================================");
                opcion = Validación.LeerCadena("Selecciona una opción: ");

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("=== MASCOTAS REGISTRADAS ===");
                        for (int i = 0; i < animales.Length; i++)
                        {
                            if (tipos[i] == 1)
                                Console.WriteLine($"  [{i + 1}] {((Perro)animales[i]).GetInfo()}");
                            else
                                Console.WriteLine($"  [{i + 1}] {((Gato)animales[i]).GetInfo()}");
                        }
                        Console.ReadKey();
                        break;

                    case "2":

                        Console.Clear();
                        Console.WriteLine("=== CREAR NUEVA CITA ===");
                        for (int i = 0; i < animales.Length; i++)
                        {
                            string nombreAnimal = animales[i].GetNombre();
                            string tipoStr = tipos[i] == 1 ? "Perro" : "Gato";
                            Console.WriteLine($"  [{i + 1}] {nombreAnimal} ({tipoStr})");
                        }

                        int idxAnimal = Validación.LeerEntero("Selecciona el número de la mascota: ", 1, cantAnimales) - 1;
                        string fecha  = Validación.LeerCadena("Fecha de la cita (dd/mm/aaaa): ");

                        Cita nuevaCita = new Cita(animales[idxAnimal], fecha, tipos[idxAnimal]);
                        citas[totalCitas] = nuevaCita;
                        totalCitas++;

                        Console.WriteLine($"\n Cita creada para {animales[idxAnimal].GetNombre()} el {fecha}.");
                        Console.ReadKey();
                        break;

                    case "3":

                        Console.Clear();
                        Console.WriteLine("=== CITAS Y COSTOS DE CONSULTA ===");

                        if (totalCitas == 0)
                        {
                            Console.WriteLine("  No hay citas registradas.");
                        }
                        else
                        {
                            double totalGeneral = 0;
                            for (int i = 0; i < totalCitas; i++)
                            {
                                Console.WriteLine($"\n  {i + 1}. {citas[i].GetInfo()}");
                                Console.WriteLine("  ----------------------------------------------");
                                totalGeneral += citas[i].GetCostoConsulta();
                            }
                            Console.WriteLine($"\n  TOTAL A COBRAR: ${totalGeneral:F2}");
                        }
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
