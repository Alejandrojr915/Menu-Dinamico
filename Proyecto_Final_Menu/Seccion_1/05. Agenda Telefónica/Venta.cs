
namespace Proyecto_Final_Menu._4._Inventario_y_Ventas
{
    internal class Venta
    {
       
        private Producto[] productosComprados;

        public Venta(Producto[] productosComprados)
        {
            this.productosComprados = productosComprados;
        }

        public Producto[] GetProductosComprados() { return productosComprados; }

       
        public double CalcularTotal()
        {
            double total = 0;
            for (int i = 0; i < productosComprados.Length; i++)
            {
              
                if (productosComprados[i] != null)
                {
                    total += productosComprados[i].GetPrecio();
                }
            }
            return total;
        }

        
        public double AplicarDescuento(double porcentaje)
        {
            double totalActual = CalcularTotal();

           
            if (porcentaje > 0 && porcentaje <= 100)
            {
                double descuento = totalActual * (porcentaje / 100);
                return totalActual - descuento;
            }

            return totalActual;
        }
    }
}
