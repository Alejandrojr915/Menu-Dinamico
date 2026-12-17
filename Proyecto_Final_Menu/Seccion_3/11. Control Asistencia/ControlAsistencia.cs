using Proyecto_Final_Menu.Seccion_3._11._Control_Asistencia;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlAsistencia
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("     SISTEMA DE CONTROL DE ASISTENCIA         ");
            Console.WriteLine("==============================================");

            int cantAlumnos = Validación.LeerEntero("¿Cuántos alumnos hay en el grupo?: ", 1, 100);
            int totalDias   = Validación.LeerEntero("¿Cuántos días de clase se registrarán?: ", 1, 60);

            Alumno[] alumnos = new Alumno[cantAlumnos];

            for (int i = 0; i < cantAlumnos; i++)
            {
                Console.WriteLine($"\n--- Datos del Alumno #{i + 1} ---");
                string nombre    = Validación.LeerCadenaSoloLetras("Nombre: ");
                string matricula = Validación.LeerCadena("Matrícula: ");
                alumnos[i] = new Alumno(nombre, matricula, totalDias);
            }

            for (int dia = 0; dia < totalDias; dia++)
            {
                Console.Clear();
                Console.WriteLine($"=== Asistencia — Día {dia + 1} de {totalDias} ===");

                for (int i = 0; i < cantAlumnos; i++)
                {
                    Console.Write($"  {alumnos[i].GetNombre()} ({alumnos[i].GetMatricula()}) — ¿Asistió? (1=Sí / 0=No): ");
                    int resp = Validación.LeerEntero("", 0, 1);
                    alumnos[i].RegistrarAsistencia(dia, resp == 1);
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       REPORTE FINAL DE ASISTENCIAS           ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < alumnos.Length; i++)
            {
                double porcentaje = alumnos[i].CalcularPorcentaje();
                Console.WriteLine($"\n  {alumnos[i].GetInfo()}");

                if (porcentaje >= 80)
                    Console.WriteLine(" Puede presentar examen ordinario.");
                else
                    Console.WriteLine("  Debe ir a extraordinario (asistencia insuficiente).");

                Console.WriteLine("  ----------------------------------------------");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
