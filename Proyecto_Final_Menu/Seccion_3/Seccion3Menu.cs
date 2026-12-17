using Proyecto_Final_Menu.V_D;
using Spectre.Console;

namespace Proyecto_Final_Menu.Seccion3
{
    internal class Seccion3Menu
    {
        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                AnsiConsole.Write(
                    new FigletText("SECCION 3")
                        .Centered()
                        .Color(Color.Magenta));
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("       SECCIÓN 11 - 15 EJERCICIOS          ");
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("11. Control de Asistencia ");
                Design.EscribirCentrado("12. Figuras Geométricas");
                Design.EscribirCentrado("13. Cine y Boletos ");
                Design.EscribirCentrado("14. Hospital y Pacientes ");
                Design.EscribirCentrado("15. Tienda de Videojuegos ");
                Design.EscribirCentrado("0. Volver al Menú Principal");
                Design.EscribirCentrado("========================================");
                int anchoConsola = Console.WindowWidth;
                int anchoMenu = 40;
                int espaciosIzquierda = (anchoConsola - anchoMenu) / 2;
                Console.Write(new string(' ', espaciosIzquierda));
                string opcion = Validación.LeerCadena("Selecciona una opción: ");
                switch (opcion)
                {
                    case "11":
                        ControlAsistencia.Ejecutar();
                        break;
                    case "12":
                        ControlFiguras.Ejecutar();
                        break;
                    case "13":
                        ControlCine.Ejecutar();
                        break;
                    case "14":
                        ControlHospital.Ejecutar();
                        break;
                    case "15":
                        ControlTiendaVideojuegos.Ejecutar();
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
