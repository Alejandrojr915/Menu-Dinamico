using Proyecto_Final_Menu.V_D;
using Spectre.Console;

namespace Proyecto_Final_Menu.Seccion4
{
    internal class Seccion4Menu
    {
        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                AnsiConsole.Write(
                    new FigletText("SECCION 4")
                        .Centered()
                        .Color(Color.Red));
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("       SECCIÓN 16 - 20 EJERCICIOS          ");
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("16. Evaluación Deportiva ");
                Design.EscribirCentrado("17. Control de Computadoras ");
                Design.EscribirCentrado("18. Sistema de Paquetería ");
                Design.EscribirCentrado("19. Control Escolar con Materias ");
                Design.EscribirCentrado("20. Veterinaria Integral ");
                Design.EscribirCentrado("0. Volver al Menú Principal");
                Design.EscribirCentrado("========================================");
                int anchoConsola = Console.WindowWidth;
                int anchoMenu = 40;
                int espaciosIzquierda = (anchoConsola - anchoMenu) / 2;
                Console.Write(new string(' ', espaciosIzquierda));
                string opcion = Validación.LeerCadena("Selecciona una opción: ");
                switch (opcion)
                {
                    case "16":
                        ControlDeportiva.Ejecutar();
                        break;
                    case "17":
                        ControlComputadoras.Ejecutar();
                        break;
                    case "18":
                        ControlPaqueteria.Ejecutar();
                        break;
                    case "19":
                        ControlEscolar.Ejecutar();
                        break;
                    case "20":
                        ControlVeterinaria.Ejecutar();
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
