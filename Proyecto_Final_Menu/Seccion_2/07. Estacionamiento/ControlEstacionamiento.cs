using Proyecto_Final_Menu.Seccion_2._7._Estacionamiento;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlEstacionamiento
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("    SISTEMA DE VEHÍCULOS Y ESTACIONAMIENTO    ");
            Console.WriteLine("==============================================");

            int cantidad = Validación.LeerEntero("¿Cuántos vehículos deseas registrar?: ", 1, 50);

            Vehiculo[] vehiculos = new Vehiculo[cantidad];
            int[] horasEstancia = new int[cantidad];
            int[] tipos = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Vehículo #{i + 1} ---");
                Console.WriteLine("Selecciona el tipo de vehículo:");
                Console.WriteLine("  1. Automóvil");
                Console.WriteLine("  2. Motocicleta");
                int tipo = Validación.LeerEntero("Tipo: ", 1, 2);

                string placa = Validación.LeerCadena("Placa: ");
                string marca = Validación.LeerCadenaSoloLetras("Marca: ");
                string horaEntrada = Validación.LeerCadena("Hora de entrada (ej. 10:30): ");
                int horas = Validación.LeerEntero("Horas de estancia: ", 1, 24);

                horasEstancia[i] = horas;
                tipos[i] = tipo;

                switch (tipo)
                {
                    case 1:
                        int puertas = Validación.LeerEntero("Número de puertas: ", 2, 5);
                        vehiculos[i] = new Automovil(placa, marca, horaEntrada, puertas);
                        break;
                    case 2:
                        int cilindrada = Validación.LeerEntero("Cilindrada (cc): ", 50, 2000);
                        vehiculos[i] = new Motocicleta(placa, marca, horaEntrada, cilindrada);
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("          COBRO FINAL DEL ESTACIONAMIENTO     ");
            Console.WriteLine("==============================================");

            for (int i = 0; i < vehiculos.Length; i++)
            {
                double cobro = 0;
                string info = "";

                if (tipos[i] == 1)
                {
                    Automovil auto = (Automovil)vehiculos[i];
                    cobro = auto.CalcularCobro(horasEstancia[i]);
                    info = auto.GetInfoAuto();
                }
                else
                {
                    Motocicleta moto = (Motocicleta)vehiculos[i];
                    cobro = moto.CalcularCobro(horasEstancia[i]);
                    info = moto.GetInfoMoto();
                }

                Console.WriteLine($"\n  Vehículo #{i + 1}:");
                Console.WriteLine($"  {info}");
                Console.WriteLine($"  Horas: {horasEstancia[i]} | Cobro Total: ${cobro:F2}");
                Console.WriteLine("  ----------------------------------------------");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
