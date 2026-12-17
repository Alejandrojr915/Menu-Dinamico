using Proyecto_Final_Menu.Seccion_4._19._Control_Escolar;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlEscolar
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("   SISTEMA DE CONTROL ESCOLAR CON MATERIAS    ");
            Console.WriteLine("==============================================");

            int cantAlumnos   = Validación.LeerEntero("¿Cuántos alumnos hay?: ", 1, 100);
            int cantMaterias  = Validación.LeerEntero("¿Cuántas materias tiene cada alumno?: ", 1, 20);

            Alumno[] alumnos = new Alumno[cantAlumnos];

            for (int i = 0; i < cantAlumnos; i++)
            {
                Console.WriteLine($"\n--- Alumno #{i + 1} ---");
                string nombre = Validación.LeerCadenaSoloLetras("Nombre: ");
                alumnos[i] = new Alumno(nombre, cantMaterias);

                for (int m = 0; m < cantMaterias; m++)
                {
                    Console.WriteLine($"  Materia #{m + 1}:");
                    string nombreMateria = Validación.LeerCadena("    Nombre de la materia: ");
                    double calificacion  = Validación.LeerDecimal("    Calificación (0 A 100): ", 0.0, 100.0);
                    alumnos[i].AgregarMateria(new Materia(nombreMateria, calificacion));
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("        REPORTE GENERAL DE ALUMNOS            ");
            Console.WriteLine("==============================================");

            double sumaPromedios = 0;
            int aprobados = 0;
            int reprobados = 0;

            for (int i = 0; i < alumnos.Length; i++)
            {
                Console.WriteLine($"\n  {i + 1}. {alumnos[i].GetInfo()}");
                Console.WriteLine("  ----------------------------------------------");

                sumaPromedios += alumnos[i].CalcularPromedio();

                if (alumnos[i].ObtenerEstado() == "Aprobado")
                    aprobados++;
                else
                    reprobados++;
            }

            double promedioGeneral = cantAlumnos > 0 ? sumaPromedios / cantAlumnos : 0;

            Console.WriteLine($"\n  PROMEDIO GENERAL DEL GRUPO: {promedioGeneral:F2}");
            Console.WriteLine($"  Alumnos aprobados:  {aprobados}");
            Console.WriteLine($"  Alumnos reprobados: {reprobados}");

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
