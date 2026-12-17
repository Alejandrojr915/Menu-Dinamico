namespace Proyecto_Final_Menu.Seccion_2._6._Reservacion_Hotel
{
    public class Habitacion
    {
        private int numero;
        private string tipo;
        private double precioPorNoche;
        private bool disponible;

        public Habitacion(int numero, string tipo, double precioPorNoche, bool disponible)
        {
            this.numero = numero;
            this.tipo = tipo;
            this.precioPorNoche = precioPorNoche;
            this.disponible = disponible;
        }

        public int GetNumero() { return numero; }
        public void SetNumero(int numero) { this.numero = numero; }

        public string GetTipo() { return tipo; }
        public void SetTipo(string tipo) { this.tipo = tipo; }

        public double GetPrecioPorNoche() { return precioPorNoche; }
        public void SetPrecioPorNoche(double precio) { this.precioPorNoche = precio; }

        public bool GetDisponible() { return disponible; }
        public void SetDisponible(bool disponible) { this.disponible = disponible; }

        public string GetInfo()
        {
            string estado = disponible ? "Disponible" : "Ocupada";
            return $"Habitación #{numero} | Tipo: {tipo} | Precio/Noche: ${precioPorNoche:F2} | Estado: {estado}";
        }
    }
}
