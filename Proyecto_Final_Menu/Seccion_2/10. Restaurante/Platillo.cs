namespace Proyecto_Final_Menu.Seccion_2._10._Restaurante
{
    public class Platillo
    {
        private string nombre;
        private double precio;

        public Platillo(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public double GetPrecio() { return precio; }
        public void SetPrecio(double precio) { this.precio = precio; }

        public string GetInfo()
        {
            return $"{nombre}: ${precio:F2}";
        }
    }
}
