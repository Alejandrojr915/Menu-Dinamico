namespace Proyecto_Final_Menu.V_D
{
    internal static class Validación
    {
        public static string LeerCadena(string mensaje)
        {
            string entrada;
            while (true)
            {
                Console.Write(mensaje);
                entrada = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(entrada))
                {
                    return entrada;
                }
                Console.WriteLine("Error: El campo no puede estar vacío.");
            }
        }

        public static int LeerEntero(string mensaje, int min = int.MinValue, int max = int.MaxValue)
        {
            int resultado;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out resultado) && resultado >= min && resultado <= max)
                {
                    return resultado;
                }
                Console.WriteLine($"Error: Debe ser un número entero válido entre {min} y {max}.");
            }
        }

        public static double LeerDecimal(string mensaje, double min = 0.0, double max = double.MaxValue)
        {
            double resultado;
            while (true)
            {
                Console.Write(mensaje);
                if (double.TryParse(Console.ReadLine(), out resultado) && resultado >= min && resultado <= max)
                {
                    return resultado;
                }
                Console.WriteLine($"Error: Debe ser un número decimal válido entre {min} y {max}.");
            }
        }

        public static string LeerCadenaSoloLetras(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine()!;

                if (string.IsNullOrWhiteSpace(entrada))
                {
                    Console.WriteLine("Error: El campo no puede estar vacío.");
                    continue;
                }

                bool esValido = true;
                foreach (char c in entrada)
                {
                    if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                    {
                        esValido = false;
                        break;
                    }
                }

                if (esValido) return entrada;
                Console.WriteLine("Error: Solo se permiten letras y espacios.");
            }
        }
    }
}
