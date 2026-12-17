using Proyecto_Final_Menu.Seccion_2._9._Cajero_Automatico;
using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu
{
    internal static class ControlCajero
    {

        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("==============================================");
            Console.WriteLine("         SISTEMA DE CAJERO AUTOMÁTiCO         ");
            Console.WriteLine("==============================================");

            int cantCuentas = Validación.LeerEntero("¿Cuántas cuentas deseas registrar?: ", 1, 20);
            CuentaBancaria[] cuentas = new CuentaBancaria[cantCuentas];

            for (int i = 0; i < cantCuentas; i++)
            {
                Console.WriteLine($"\n--- Datos de la Cuenta #{i + 1} ---");
                string titular = Validación.LeerCadenaSoloLetras("Titular: ");
                string numeroCuenta = Validación.LeerCadena("Número de cuenta: ");
                double saldoInicial = Validación.LeerDecimal("Saldo inicial: $", 0.0, 9999999.0);
                cuentas[i] = new CuentaBancaria(titular, numeroCuenta, saldoInicial);
            }

            string opcion;
            do
            {

                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("              CAJERO AUTOMÁTICO               ");
                Console.WriteLine("==============================================");
                Console.WriteLine("  [1] Depositar");
                Console.WriteLine("  [2] Retirar");
                Console.WriteLine("  [3] Consultar saldo");
                Console.WriteLine("  [4] Ver todas las cuentas");
                Console.WriteLine("  [0] Volver al menú");
                Console.WriteLine("==============================================");

                opcion = Validación.LeerCadena("Selecciona una opción: ");

                if (opcion == "1" || opcion == "2" || opcion == "3")
                {

                    string numBuscar = Validación.LeerCadena("Ingresa el número de cuenta: ");
                    CuentaBancaria cuentaEncontrada = null!;

                    for (int i = 0; i < cuentas.Length; i++)
                    {
                        if (cuentas[i].GetNumeroCuenta() == numBuscar)
                        {
                            cuentaEncontrada = cuentas[i];
                            break;
                        }
                    }

                    if (cuentaEncontrada == null)
                    {
                        Console.WriteLine("Error: Cuenta no encontrada.");
                        Console.ReadKey();
                        continue;
                    }

                    Console.WriteLine($"\n  {cuentaEncontrada.GetInfo()}");

                    switch (opcion)
                    {
                        case "1":
                            double montoDeposito = Validación.LeerDecimal("Monto a depositar: $", 0.01, 999999.0);
                            if (Validaciones.EsMontoValido(montoDeposito))
                            {
                                Console.WriteLine(cuentaEncontrada.Depositar(montoDeposito));
                            }
                            else
                            {
                                Console.WriteLine("Error: Monto inválido.");
                            }
                            Console.ReadKey();
                            break;
                        case "2":
                            double montoRetiro = Validación.LeerDecimal("Monto a retirar: $", 0.01, 999999.0);
                            if (Validaciones.EsMontoValido(montoRetiro))
                            {
                                Console.WriteLine(cuentaEncontrada.Retirar(montoRetiro));
                            }
                            else
                            {
                                Console.WriteLine("Error: Monto inválido.");
                            }
                            Console.ReadKey();
                            break;
                        case "3":
                            Console.WriteLine(cuentaEncontrada.ConsultarSaldo());
                            Console.ReadKey();
                            break;
                    }
                }
                else if (opcion == "4")
                {
                    Console.Clear();
                    Console.WriteLine("==============================================");
                    Console.WriteLine("           TODAS LAS CUENTAS                 ");
                    Console.WriteLine("==============================================");
                    for (int i = 0; i < cuentas.Length; i++)
                    {
                        Console.WriteLine($"  {i + 1}. {cuentas[i].GetInfo()}");
                    }
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }
                else if (opcion != "0")
                {
                    Console.WriteLine("\nOpción no válida. Intenta de nuevo.");
                    Console.ReadKey();
                }

            } while (opcion != "0");
        }
    }
}

