namespace Proyecto_Final_Menu.Seccion_2._10._Restaurante
{
    public class Pedido
    {
        private Platillo[] platillos;
        private int cantidadPlatillos;

        public Pedido(int capacidadMaxima)
        {
            this.platillos = new Platillo[capacidadMaxima];
            this.cantidadPlatillos = 0;
        }

        public int GetCantidadPlatillos() { return cantidadPlatillos; }

        public string AgregarPlatillo(Platillo p)
        {
            if (cantidadPlatillos < platillos.Length)
            {
                platillos[cantidadPlatillos] = p;
                cantidadPlatillos++;
                return $"Platillo '{p.GetNombre()}' agregado al pedido.";
            }
            else
            {
                return "No se pueden agregar más platillos. El pedido está lleno.";
            }
        }

        public double CalcularTotal()
        {
            double total = 0;
            for (int i = 0; i < cantidadPlatillos; i++)
            {
                total += platillos[i].GetPrecio();
            }
            return total;
        }

        public string GetInfo()
        {
            string ticket = "  ======= TICKET DEL PEDIDO =======\n";
            for (int i = 0; i < cantidadPlatillos; i++)
            {
                ticket += $"    {i + 1}. {platillos[i].GetInfo()}\n";
            }
            double total = CalcularTotal();
            ticket += $"  ----------------------------------\n";
            ticket += $"  Subtotal: ${total:F2}\n";

            if (total > 500)
            {
                double descuento = total * 0.10;
                double totalConDescuento = total - descuento;
                ticket += $"  Descuento (10%): -${descuento:F2}\n";
                ticket += $"  TOTAL A PAGAR:   ${totalConDescuento:F2}\n";
            }
            else
            {
                ticket += $"  TOTAL A PAGAR:   ${total:F2}\n";
            }
            ticket += "  ==================================";
            return ticket;
        }
    }
}
