using Proyecto_Final_Menu.V_D;
using Spectre.Console;

namespace Proyecto_Final_Menu.Seccion2
{
    internal class Seccion2Menu
    {
        public static void Ejecutar()
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();

                AnsiConsole.Write(
                    new FigletText("SECCION 2")
                        .Centered()
                        .Color(Color.Yellow));

                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("       SECCIÓN 6 - 10 EJERCICIOS          ");
                Design.EscribirCentrado("========================================");
                Design.EscribirCentrado("6. Reservación de Hotel ");
                Design.EscribirCentrado("7. Vehículos y Estacionamiento ");
                Design.EscribirCentrado("8. Cursos y Profesores ");
                Design.EscribirCentrado("9. Cajero Automático ");
                Design.EscribirCentrado("10. Pedidos de Restaurante ");
                Design.EscribirCentrado("0. Volver al Menú Principal");
                Design.EscribirCentrado("========================================");

                int anchoConsola = Console.WindowWidth;
                int anchoMenu = 40;
                int espaciosIzquierda = (anchoConsola - anchoMenu) / 2;
                Console.Write(new string(' ', espaciosIzquierda));

                string opcion = Validación.LeerCadena("Selecciona una opción: ");

                switch (opcion)
                {
                    case "6":
                        ControlHotel.Ejecutar();
                        break;
                    case "7":
                        ControlEstacionamiento.Ejecutar();
                        break;
                    case "8":
                        ControlCursos.Ejecutar();
                        break;
                    case "9":
                        ControlCajero.Ejecutar();
                        break;
                    case "10":
                        ControlRestaurante.Ejecutar();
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
