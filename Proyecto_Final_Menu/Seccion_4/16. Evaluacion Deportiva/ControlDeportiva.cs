using Proyecto_Final_Menu.Seccion_4._16._Evaluacion_Deportiva;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlDeportiva
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("      SISTEMA DE EVALUACIÓ DEPORTIVA         ");
            Console.WriteLine("==============================================");

            int cantidad = Validación.LeerEntero("¿Cuántos deportistas deseas registrar?: ", 1, 50);

            Deportista[] deportistas = new Deportista[cantidad];

            int[] tipos = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Deportista #{i + 1} ---");
                Console.WriteLine("  Tipo:");
                Console.WriteLine("  [1] Futbolista");
                Console.WriteLine("  [2] Nadador");
                int tipo = Validación.LeerEntero("  Selecciona: ", 1, 2);

                string nombre = Validación.LeerCadenaSoloLetras("  Nombre: ");
                int edad      = Validación.LeerEntero("  Edad: ", 1, 100);

                tipos[i] = tipo;

                switch (tipo)
                {
                    case 1:
                        int goles = Validación.LeerEntero("  Goles anotados: ", 0, 9999);
                        deportistas[i] = new Futbolista(nombre, edad, goles);
                        break;
                    case 2:
                        int medallas = Validación.LeerEntero("  Medallas obtenidas: ", 0, 9999);
                        deportistas[i] = new Nadador(nombre, edad, medallas);
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       REPORTE DE RENDIMIENTO DEPORTIVO       ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < deportistas.Length; i++)
            {
                if (tipos[i] == 1)
                {
                    Futbolista f = (Futbolista)deportistas[i];
                    Console.WriteLine($"\n  {i + 1}. {f.GetInfo()}");
                }
                else
                {
                    Nadador n = (Nadador)deportistas[i];
                    Console.WriteLine($"\n  {i + 1}. {n.GetInfo()}");
                }
                Console.WriteLine("  ----------------------------------------------");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
