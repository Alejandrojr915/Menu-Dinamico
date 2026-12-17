using Proyecto_Final_Menu.Biblioteca;
using Proyecto_Final_Menu.V_D;

namespace Proyecto_Final_Menu
{
    internal static class ControlBiblioteca
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("--- SISTEMA DE BIBLIOTECA ---");

            Libro[] libros = new Libro[]
            {
                new Libro("C# Avanzado", "Harvey Deitel"),
                new Libro("Patrones de Diseño", "Gang of Four"),
                new Libro("Clean Code", "Robert C. Martin")
            };

            Usuario[] usuarios = new Usuario[]
            {
                new Usuario("Alejandro", "A0123"),
                new Usuario("Sofia", "B4567")
            };

            Prestamo[] prestamos = new Prestamo[10];
            int contadorPrestamos = 0;
            string continuar;

            do
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        CATÁLOGO DE LIBROS DISPONIBLES  ");
                Console.WriteLine("========================================");
                for (int i = 0; i < libros.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {libros[i].GetInfo()}");
                }

                Console.WriteLine("\n========================================");
                Console.WriteLine("        LISTA DE USUARIOS REGISTRADOS   ");
                Console.WriteLine("========================================");
                for (int i = 0; i < usuarios.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {usuarios[i].GetNombre()} - Matrícula: {usuarios[i].GetMatricula()}");
                }

                Console.WriteLine("\n--- Registrar Nuevo Préstamo ---");
                int subLibro = Validación.LeerEntero("Selecciona el número de libro: ", 1, libros.Length) - 1;
                int subUsuario = Validación.LeerEntero("Selecciona el número de usuario: ", 1, usuarios.Length) - 1;

                Prestamo nuevoPrestamo = new Prestamo(libros[subLibro], usuarios[subUsuario]);

                if (nuevoPrestamo.RealizarPrestamo())
                {
                    prestamos[contadorPrestamos] = nuevoPrestamo;
                    contadorPrestamos++;
                    Console.WriteLine("\n¡Préstamo realizado con éxito!");
                }
                else
                {
                    Console.WriteLine("\nLo sentimos, el libro NO está disponible actualmente.");
                }

                continuar = Validación.LeerCadena("\n¿Deseas realizar otro préstamo? (s/n): ").ToLower();

            } while (continuar == "s" && contadorPrestamos < prestamos.Length);

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("               REPORTE DE PRÉSTAMOS               ");
            Console.WriteLine("==================================================");

            if (contadorPrestamos == 0)
            {
                Console.WriteLine("No se realizaron préstamos en esta sesión.");
            }
            else
            {
                for (int i = 0; i < contadorPrestamos; i++)
                {
                    Console.WriteLine(prestamos[i].GetInfo());
                    Console.WriteLine("--------------------------------------------------");
                }
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}

