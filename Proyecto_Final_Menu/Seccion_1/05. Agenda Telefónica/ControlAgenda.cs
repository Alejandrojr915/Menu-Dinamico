using Proyecto_Final_Menu.V_D;


namespace Proyecto_Final_Menu.Seccion_1._5._Agenda_Telefónica
{
    internal static class ControlAgenda
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("--- SISTEMA DE AGENDA TELEFÓNICA ---");

            
            int cantidad = Validación.LeerEntero("¿Cuántos contactos deseas registrar en tu agenda?: ", 1, 100);
            Contacto[] agenda = new Contacto[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Registro del Contacto #{i + 1} ---");
                string nombre = Validación.LeerCadenaSoloLetras("Nombre completo: ");

                
                string telefono = Validación.LeerCadena("Número telefónico: ");

                agenda[i] = new Contacto(nombre, telefono);
            }

            
            string continuar;
            do
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("          BÚSQUEDA DE CONTACTOS         ");
                Console.WriteLine("========================================");

                string terminoBusqueda = Validación.LeerCadenaSoloLetras("Ingresa el nombre del contacto a buscar: ");

                Console.WriteLine("\n--- Resultados de la búsqueda ---");
                bool seEncontroAlguien = false;

                
                for (int i = 0; i < agenda.Length; i++)
                {
                   
                    if (agenda[i] != null && agenda[i].CoincideNombre(terminoBusqueda))
                    {
                        Console.WriteLine(agenda[i].GetInfo());
                        seEncontroAlguien = true;
                    }
                }

                if (!seEncontroAlguien)
                {
                    Console.WriteLine("No se encontraron contactos con ese nombre.");
                }

                Console.WriteLine("========================================");
                continuar = Validación.LeerCadena("¿Deseas realizar otra búsqueda? (s/n): ").ToLower();

            } while (continuar == "s");

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
