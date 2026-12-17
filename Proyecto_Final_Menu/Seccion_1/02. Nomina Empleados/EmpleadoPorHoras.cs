using Proyecto_Final_Menu.Nomina_Empleados;

namespace Proyecto_Final_Menu
{
    internal class EmpleadoPorHoras : Empleado
    {
        private int horasTrabajadas;
        private double pagoHora;

        public EmpleadoPorHoras(string nombre, int edad, int horasTrabajadas, double pagoHora)
            : base(nombre, edad)
        {
            this.horasTrabajadas = horasTrabajadas;
            this.pagoHora = pagoHora;
        }

        // Getters y Setters
        public int GetHorasTrabajadas() { return horasTrabajadas; }
        public void SetHorasTrabajadas(int horas) { this.horasTrabajadas = horas; }
        public double GetPagoHora() { return pagoHora; }
        public void SetPagoHora(double pago) { this.pagoHora = pago; }

        public double CalcularSalario()
        {
            return horasTrabajadas * pagoHora;
        }

        public string GetInfo()
        {
            return $"{ObtenerDatos()} | Tipo: Por Horas | Salario Total: ${CalcularSalario():F2}";
        }
    }
}
