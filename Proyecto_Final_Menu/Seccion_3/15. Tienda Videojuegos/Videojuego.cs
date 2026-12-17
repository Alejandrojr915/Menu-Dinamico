namespace Proyecto_Final_Menu.Seccion_3._15._Tienda_Videojuegos
{
    public class Videojuego
    {
        private string titulo;
        private string consola;
        private double precio;
        private int stock;

        public Videojuego(string titulo, string consola, double precio, int stock)
        {
            this.titulo = titulo;
            this.consola = consola;
            this.precio = precio;
            this.stock = stock;
        }

        public string GetTitulo() { return titulo; }
        public void SetTitulo(string titulo) { this.titulo = titulo; }

        public string GetConsola() { return consola; }
        public void SetConsola(string consola) { this.consola = consola; }

        public double GetPrecio() { return precio; }
        public void SetPrecio(double precio) { this.precio = precio; }

        public int GetStock() { return stock; }
        public void SetStock(int stock) { this.stock = stock; }

        public string ReducirStock(int cantidad)
        {
            if (cantidad <= stock)
            {
                stock -= cantidad;
                return $"Stock reducido correctamente. Stock restante de '{titulo}': {stock}";
            }
            else
            {
                return $"Error: Stock insuficiente. Solo quedan {stock} unidad(es) de '{titulo}'.";
            }
        }

        public string GetInfo()
        {
            return $"Título: {titulo} | Consola: {consola} | Precio: ${precio:F2} | Stock: {stock}";
        }
    }
}
