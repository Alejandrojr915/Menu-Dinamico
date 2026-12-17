namespace Proyecto_Final_Menu.Seccion_2._6._Reservacion_Hotel
{
    public class Reservacion
    {

        private string nombreCliente;
        private int diasHospedaje;
        private Habitacion habitacion;

        public Reservacion(string nombreCliente, int diasHospedaje, Habitacion habitacion)
        {
            this.nombreCliente = nombreCliente;
            this.diasHospedaje = diasHospedaje;
            this.habitacion = habitacion;
        }

        public string GetNombreCliente() { return nombreCliente; }
        public void SetNombreCliente(string nombre) { this.nombreCliente = nombre; }

        public int GetDiasHospedaje() { return diasHospedaje; }
        public void SetDiasHospedaje(int dias) { this.diasHospedaje = dias; }

        public Habitacion GetHabitacion() { return habitacion; }
        public void SetHabitacion(Habitacion h) { this.habitacion = h; }

        public double CalcularTotal()
        {
            return diasHospedaje * habitacion.GetPrecioPorNoche();
        }

        public string RealizarReservacion()
        {
            if (habitacion.GetDisponible())
            {
                habitacion.SetDisponible(false);
                return $"Reservación realizada con éxito para {nombreCliente}.";
            }
            else
            {
                return $"Error: La habitación #{habitacion.GetNumero()} ya no está disponible.";
            }
        }

        public string GetInfo()
        {
            return $"Cliente: {nombreCliente} | Días: {diasHospedaje} | " +
                   $"Habitación #{habitacion.GetNumero()} ({habitacion.GetTipo()}) | " +
                   $"Total: ${CalcularTotal():F2}";
        }
    }
}
