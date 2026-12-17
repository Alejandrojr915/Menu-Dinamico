namespace Proyecto_Final_Menu.Seccion_3._13._Cine_Boletos
{
    public class Boleto
    {

        private const double PRECIO_BOLETO = 90.0;

        private Pelicula pelicula;
        private int cantidadBoletos;

        public Boleto(Pelicula pelicula, int cantidadBoletos)
        {
            this.pelicula = pelicula;
            this.cantidadBoletos = cantidadBoletos;
        }

        public Pelicula GetPelicula() { return pelicula; }
        public void SetPelicula(Pelicula p) { this.pelicula = p; }

        public int GetCantidadBoletos() { return cantidadBoletos; }
        public void SetCantidadBoletos(int cantidad) { this.cantidadBoletos = cantidad; }

        public string VenderBoletos()
        {
            if (cantidadBoletos <= pelicula.GetAsientosDisponibles())
            {
                int nuevosAsientos = pelicula.GetAsientosDisponibles() - cantidadBoletos;
                pelicula.SetAsientosDisponibles(nuevosAsientos);
                return $"Venta exitosa: {cantidadBoletos} boleto(s) para '{pelicula.GetTitulo()}'.";
            }
            else
            {
                return $"Error: Solo quedan {pelicula.GetAsientosDisponibles()} asiento(s) disponibles para '{pelicula.GetTitulo()}'.";
            }
        }

        public double CalcularTotal()
        {
            return cantidadBoletos * PRECIO_BOLETO;
        }

        public string GetInfo()
        {
            return $"Película: {pelicula.GetTitulo()} | Boletos: {cantidadBoletos} | " +
                   $"Precio unitario: ${PRECIO_BOLETO:F2} | Total: ${CalcularTotal():F2}";
        }
    }
}
