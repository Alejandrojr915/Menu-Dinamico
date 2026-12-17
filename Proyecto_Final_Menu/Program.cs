using Proyecto_Final_Menu.Seccion1;
using Proyecto_Final_Menu.Seccion2;
using Proyecto_Final_Menu.Seccion3;
using Proyecto_Final_Menu.Seccion4;
using Proyecto_Final_Menu.V_D;
using Spectre.Console;
using System.Text;

namespace Proyecto_Final_Menu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool salir = false;

            while (!salir)
            {
                Console.Clear();

                AnsiConsole.Write(
                    new FigletText("MENU PRINCIPAL")
                        .Centered()
                        .Color(Color.Green));

                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("          PROYECTO FINAL - MENÚ          ");
                Design.EscribirCentrado("           20 EJERCICIOS - 4 SECCIÓNES     ");
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("");
                Design.EscribirCentrado("SECCIONES DISPONIBLES:");
                Design.EscribirCentrado("");
                Design.EscribirCentrado("1. Sección 1");
                Design.EscribirCentrado("2. Sección 2");
                Design.EscribirCentrado("3. Sección 3");
                Design.EscribirCentrado("4. Sección 4");
                Design.EscribirCentrado("");
                Design.EscribirCentrado("0. Salir");
                Design.EscribirCentrado("========================================");

                int anchoConsola = Console.WindowWidth;
                int anchoMenu = 40;
                int espaciosIzquierda = (anchoConsola - anchoMenu) / 2;
                Console.Write(new string(' ', espaciosIzquierda));

                string opcion = Validación.LeerCadena("Selecciona una opción: ");

                switch (opcion)
                {
                    case "1":
                        Seccion1Menu.Ejecutar();
                        break;
                    case "2":
                        Seccion2Menu.Ejecutar();
                        break;
                    case "3":
                        Seccion3Menu.Ejecutar();
                        break;
                    case "4":
                        Seccion4Menu.Ejecutar();
                        break;
                    case "0":
                        salir = true;
                        Console.Clear();
                        AnsiConsole.Write(
                            new FigletText("¡HASTA LUEGO!")
                                .Centered()
                                .Color(Color.Yellow));
                        Design.EscribirCentrado("");
                        Design.EscribirCentrado("Presiona cualquier tecla para salir...");
                        Console.ReadKey();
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
