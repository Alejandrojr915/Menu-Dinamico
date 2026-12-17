using Proyecto_Final_Menu.Nomina_Empleados;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlNomina
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("--- SISTEMA DE NÓMINA DE EMPLEADOS ---");

            int cantidad = Validación.LeerEntero("¿Cuántos empleados deseas registrar?: ", 1, 500);
            Empleado[] empleados = new Empleado[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Registro del Empleado #{i + 1} ---");
                string nombre = Validación.LeerCadenaSoloLetras("Nombre: ");
                int edad = Validación.LeerEntero("Edad: ", 18, 80);

                Console.WriteLine("Selecciona el tipo de empleado:");
                Console.WriteLine("1. Empleado Base");
                Console.WriteLine("2. Empleado Por Horas");

                int tipo = Validación.LeerEntero("Opción: ", 1, 2);

                switch (tipo)
                {
                    case 1:
                        double salarioBase = Validación.LeerDecimal("Salario Base: ", 1);
                        double bono = Validación.LeerDecimal("Bono: ", 0);
                        empleados[i] = new EmpleadoBase(nombre, edad, salarioBase, bono);
                        break;
                    case 2:
                        int horas = Validación.LeerEntero("Horas Trabajadas: ", 1, 300);
                        double pagoHora = Validación.LeerDecimal("Pago por Hora: ", 1);
                        empleados[i] = new EmpleadoPorHoras(nombre, edad, horas, pagoHora);
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("               REPORTE DE NÓMINA                  ");
            Console.WriteLine("==================================================");

            for (int i = 0; i < empleados.Length; i++)
            {
                if (empleados[i] is EmpleadoBase empBase)
                {
                    Console.WriteLine(empBase.GetInfo());
                }
                else if (empleados[i] is EmpleadoPorHoras empHoras)
                {
                    Console.WriteLine(empHoras.GetInfo());
                }
                Console.WriteLine("--------------------------------------------------");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
