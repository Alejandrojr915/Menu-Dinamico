using Proyecto_Final_Menu.Seccion_2._8._Cursos_Profesores;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlCursos
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("      SISTEMA DE CURSOS Y PROFESORES          ");
            Console.WriteLine("==============================================");

            int cantProfesores = Validación.LeerEntero("¿Cuántos profesores deseas registrar?: ", 1, 20);
            Profesor[] profesores = new Profesor[cantProfesores];

            for (int i = 0; i < cantProfesores; i++)
            {
                Console.WriteLine($"\n--- Datos del Profesor #{i + 1} ---");
                string nombre = Validación.LeerCadenaSoloLetras("Nombre: ");
                string especialidad = Validación.LeerCadenaSoloLetras("Especialidad: ");
                profesores[i] = new Profesor(nombre, especialidad);
            }

            int cantCursos = Validación.LeerEntero("\n¿Cuántos cursos deseas crear?: ", 1, 20);
            Curso[] cursos = new Curso[cantCursos];

            for (int i = 0; i < cantCursos; i++)
            {
                Console.WriteLine($"\n--- Datos del Curso #{i + 1} ---");
                string nombreCurso = Validación.LeerCadena("Nombre del curso: ");

                Console.WriteLine("Profesores disponibles:");
                for (int p = 0; p < profesores.Length; p++)
                {
                    Console.WriteLine($"  [{p + 1}] {profesores[p].GetInfo()}");
                }
                int idxProf = Validación.LeerEntero("Selecciona el número del profesor: ", 1, cantProfesores) - 1;
                int maxEst = Validación.LeerEntero("Cupo máximo de estudiantes: ", 1, 100);

                cursos[i] = new Curso(nombreCurso, profesores[idxProf], maxEst);

                Console.WriteLine($"\n¿Cuántos estudiantes deseas agregar al curso '{nombreCurso}'?");
                int cantEst = Validación.LeerEntero("Cantidad: ", 0, maxEst);

                for (int e = 0; e < cantEst; e++)
                {
                    string nomEst = Validación.LeerCadenaSoloLetras($"  Nombre del estudiante #{e + 1}: ");
                    string resultado = cursos[i].AgregarEstudiante(nomEst);
                    Console.WriteLine($"  → {resultado}");
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       INFORMACIÓN COMPLETA DE CURSOS         ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < cursos.Length; i++)
            {
                Console.WriteLine($"\n  {cursos[i].GetInfo()}");
                Console.WriteLine("  Listado de estudiantes:");
                Console.WriteLine(cursos[i].MostrarEstudiantes());
                Console.WriteLine("  ----------------------------------------------");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
