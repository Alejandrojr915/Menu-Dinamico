using Proyecto_Final_Menu.Control_Estudiante;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlEstudiantes
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("--- SISTEMA DE CONTROL DE ESTUDIANTES ---");

            int cantidad = Validación.LeerEntero("¿Cuántos estudiantes deseas registrar?: ", 1, 100);
            Estudiante[] estudiantes = new Estudiante[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Datos del Estudiante #{i + 1} ---");
                string nombre = Validación.LeerCadenaSoloLetras("Nombre: ");
                int edad = Validación.LeerEntero("Edad: ", 1, 120);
                string matricula = Validación.LeerCadena("Matrícula: ");

                double[] califas = new double[3];
                for (int c = 0; c < califas.Length; c++)
                {
                    califas[c] = Validación.LeerDecimal($"Calificación {c + 1}: ", 0, 100);
                }

                estudiantes[i] = new Estudiante(nombre, edad, matricula, califas);
            }

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("             REPORTE DE ESTUDIANTES               ");
            Console.WriteLine("==================================================");

            for (int i = 0; i < estudiantes.Length; i++)
            {
                Console.WriteLine(estudiantes[i].GetInfo());
                Console.WriteLine("--------------------------------------------------");
            }
            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
