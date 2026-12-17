
namespace Proyecto_Final_Menu.Seccion_3._15._Tienda_Videojuegos
{
    public class Venta
    {

        private Videojuego[] juegosComprados;
        private int[] cantidades;
        private int totalItems;

        public Venta(int capacidadMaxima)
        {
            this.juegosComprados = new Videojuego[capacidadMaxima];
            this.cantidades = new int[capacidadMaxima];
            this.totalItems = 0;
        }

        public int GetTotalItems() { return totalItems; }

        public void AgregarItem(Videojuego juego, int cantidad)
        {
            if (totalItems < juegosComprados.Length)
            {
                juegosComprados[totalItems] = juego;
                cantidades[totalItems] = cantidad;
                totalItems++;
            }
        }

        public double CalcularTotal()
        {
            double total = 0;
            for (int i = 0; i < totalItems; i++)
            {
                total += juegosComprados[i].GetPrecio() * cantidades[i];
            }
            return total;
        }

        public string GetInfo()
        {
            string resumen = "  ======= RESUMEN DE COMPRA =======\n";
            for (int i = 0; i < totalItems; i++)
            {
                double subtotal = juegosComprados[i].GetPrecio() * cantidades[i];
                resumen += $"    {i + 1}. {juegosComprados[i].GetTitulo()} x{cantidades[i]} -  ${subtotal:F2}\n";
            }
            resumen += $"  ----------------------------------\n";
            resumen += $"  TOTAL: ${CalcularTotal():F2}\n";
            resumen += "  ==================================";
            return resumen;
        }
    }
}
