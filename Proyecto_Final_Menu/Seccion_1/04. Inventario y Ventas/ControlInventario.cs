using Proyecto_Final_Menu.V_D;
namespace Proyecto_Final_Menu._4._Inventario_y_Ventas
{
    internal class ControlInventario
    {
        public static void Ejecutar()
        {
            Console.Clear();
            Console.WriteLine("--- SISTEMA DE INVENTARIO Y VENTAS ---");

            
            int cantProductos = Validación.LeerEntero("¿Cuántos tipos de productos registrarás en el inventario?: ", 1, 50);
            Producto[] inventario = new Producto[cantProductos];

            for (int i = 0; i < cantProductos; i++)
            {
                Console.WriteLine($"\n--- Datos del Producto #{i + 1} ---");
                string nombre = Validación.LeerCadena("Nombre del producto: ");
                double precio = Validación.LeerDecimal("Precio unitario: ", 0.01);
                int stock = Validación.LeerEntero("Stock inicial: ", 1, 1000);

                inventario[i] = new Producto(nombre, precio, stock);
            }

            
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("          CARRITO DE COMPRAS            ");
            Console.WriteLine("========================================");

            int cantAComprar = Validación.LeerEntero("¿Cuántos artículos desea comprar el cliente?: ", 1, 20);
            Producto[] carrito = new Producto[cantAComprar];

            for (int i = 0; i < cantAComprar; i++)
            {
                Console.Clear();
                Console.WriteLine($"--- Selecciona el artículo #{i + 1} para el carrito ---");

                
                for (int j = 0; j < inventario.Length; j++)
                {
                    Console.WriteLine($"{j + 1}. {inventario[j].GetInfo()}");
                }

                int seleccion = Validación.LeerEntero("\nSelecciona el número de producto: ", 1, inventario.Length) - 1;

                
                if (inventario[seleccion].GetStock() > 0)
                {
                   
                    inventario[seleccion].ReducirStock(1);
                    
                    carrito[i] = inventario[seleccion];
                    Console.WriteLine($"\n¡{inventario[seleccion].GetNombre()} agregado al carrito!");
                }
                else
                {
                    Console.WriteLine("\nLo sentimos, ¡este producto está agotado! Elige otro.");
                    i--; // Decrementamos el índice 
                }
                Console.ReadKey();
            }

            // Venta y Mostrar Totales
            Venta nuevaVenta = new Venta(carrito);
            double totalOriginal = nuevaVenta.CalcularTotal();

            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("               TICKET DE VENTA                    ");
            Console.WriteLine("==================================================");
            for (int i = 0; i < carrito.Length; i++)
            {
                Console.WriteLine($"- {carrito[i].GetNombre()}: ${carrito[i].GetPrecio():F2}");
            }
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Subtotal: ${totalOriginal:F2}");

            // Ofrecer descuento opcional
            string aplicarDesc = Validación.LeerCadena("\n¿Deseas aplicar un porcentaje de descuento? (s/n): ").ToLower();
            if (aplicarDesc == "s")
            {
                double porcentaje = Validación.LeerDecimal("Ingresa el porcentaje (1 - 100): ", 1, 100);
                double totalConDescuento = nuevaVenta.AplicarDescuento(porcentaje);
                Console.WriteLine($"\nTotal con {porcentaje}% de Descuento: ${totalConDescuento:F2}");
            }
            else
            {
                Console.WriteLine($"\nTotal Final a Pagar: ${totalOriginal:F2}");
            }

            Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
            Console.ReadKey();
        }
    }
}
