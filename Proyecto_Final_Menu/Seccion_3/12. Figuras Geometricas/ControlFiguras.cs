using Proyecto_Final_Menu.Seccion_3._12._Figuras_Geometricas;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlFiguras
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("      SISTEMA DE FIGURAS GEOMÉTRICAS          ");
            Console.WriteLine("==============================================");

            int cantidad = Validación.LeerEntero("¿Cuántas figuras deseas registrar?: ", 1, 50);

            Figura[] figuras = new Figura[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Figura #{i + 1} ---");
                Console.WriteLine("  Tipo de figura:");
                Console.WriteLine("  [1] Círculo");
                Console.WriteLine("  [2] Rectángulo");
                Console.WriteLine("  [3] Triángulo");
                int tipo = Validación.LeerEntero("  Selecciona: ", 1, 3);

                switch (tipo)
                {
                    case 1:
                        double radio = Validación.LeerDecimal("  Radio: ", 0.01, 99999.0);
                        figuras[i] = new Circulo(radio);
                        break;
                    case 2:
                        double baseR = Validación.LeerDecimal("  Base: ", 0.01, 99999.0);
                        double alturaR = Validación.LeerDecimal("  Altura: ", 0.01, 99999.0);
                        figuras[i] = new Rectangulo(baseR, alturaR);
                        break;
                    case 3:
                        double baseT = Validación.LeerDecimal("  Base: ", 0.01, 99999.0);
                        double alturaT = Validación.LeerDecimal("  Altura: ", 0.01, 99999.0);
                        figuras[i] = new Triangulo(baseT, alturaT);
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("        RESULTADO DE FIGURAS Y ÁREAS          ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < figuras.Length; i++)
            {
                Console.WriteLine($"\n  {i + 1}. {figuras[i].GetInfo()}");
                Console.WriteLine("  ----------------------------------------------");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
