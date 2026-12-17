using Proyecto_Final_Menu.Seccion_4._18._Paqueteria;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlPaqueteria
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("          SISTEMA DE PAQUETERIA            ");
            Console.WriteLine("==============================================");

            int cantidad = Validación.LeerEntero("¿Cuántos paquetes deseas registrar?: ", 1, 50);
            Paquete[] paquetes = new Paquete[cantidad];
            int[] tipos = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Paquete #{i + 1} ---");
                Console.WriteLine("  Tipo:");
                Console.WriteLine("  [1] Paquete Normal");
                Console.WriteLine("  [2] Paquete Express");
                int tipo = Validación.LeerEntero("  Selecciona: ", 1, 2);

                string codigo  = Validación.LeerCadena("  Código: ");
                double peso    = Validación.LeerDecimal("  Peso (kg): ", 0.01, 9999.0);
                string destino = Validación.LeerCadena("  Destino: ");

                tipos[i] = tipo;

                if (tipo == 1)
                {
                    paquetes[i] = new Paquete(codigo, peso, destino);
                }
                else
                {
                    double recargo = Validación.LeerDecimal("  Recargo extra express: $", 0.0, 9999.0);
                    paquetes[i] = new PaqueteExpress(codigo, peso, destino, recargo);
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("       RESUMEN DE COSTOS DE ENVIO             ");
            Console.WriteLine("==============================================");

            double totalGeneral = 0;
            for (int i = 0; i < paquetes.Length; i++)
            {
                Console.WriteLine($"\n  {i + 1}. {paquetes[i].GetInfo()}");
                Console.WriteLine("  ----------------------------------------------");
                totalGeneral += paquetes[i].CalcularCostoEnvio();
            }

            Console.WriteLine($"\n  COSTO TOTAL DE TODOS LOS ENVIOS: ${totalGeneral:F2}");

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
