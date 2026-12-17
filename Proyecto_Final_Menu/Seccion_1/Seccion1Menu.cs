using Proyecto_Final_Menu._4._Inventario_y_Ventas;
using Proyecto_Final_Menu.Seccion_1._5._Agenda_Telefónica;
using Proyecto_Final_Menu.V_D;
using Spectre.Console;

namespace Proyecto_Final_Menu.Seccion1
{
    internal class Seccion1Menu
    {
        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();

                AnsiConsole.Write(
                    // no tiene coma porque afecta la visualización del texto Profe
                    new FigletText("📚 SECCION 1")
                        .Centered()
                        .Color(Color.Blue));

                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("       SECCIÓN 1 - 5 EJERCICIOS          ");
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("1. Control de Estudiantes ");
                Design.EscribirCentrado("2. Nómina de Empleados ");
                Design.EscribirCentrado("3. Biblioteca ");
                Design.EscribirCentrado("4. Inventario y Ventas ");
                Design.EscribirCentrado("5. Agenda Telefónica ");
                Design.EscribirCentrado("0. Volver al Menú Principal");
                Design.EscribirCentrado("========================================");

                int anchoConsola = Console.WindowWidth;
                int anchoMenu = 40;
                int espaciosIzquierda = (anchoConsola - anchoMenu) / 2;
                Console.Write(new string(' ', espaciosIzquierda));

                string opcion = Validación.LeerCadena("Selecciona una opción: ");

                switch (opcion)
                {
                    case "1":
                        ControlEstudiantes.Ejecutar();
                        break;
                    case "2":
                        ControlNomina.Ejecutar();
                        break;
                    case "3":
                        ControlBiblioteca.Ejecutar();
                        break;
                    case "4":
                        ControlInventario.Ejecutar();
                        break;
                    case "5":
                        ControlAgenda.Ejecutar();
                        
                        break;
                    case "0":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Intenta de nuevo.");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
