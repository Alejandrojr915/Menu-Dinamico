namespace Proyecto_Final_Menu.Nomina_Empleados
{
    internal class EmpleadoBase : Empleado
    {
        private double salarioBase;
        private double bono;

        public EmpleadoBase(string nombre, int edad, double salarioBase, double bono)
            : base(nombre, edad)
        {
            this.salarioBase = salarioBase;
            this.bono = bono;
        }

        // Getters y Setters
        public double GetSalarioBase() { return salarioBase; }
        public void SetSalarioBase(double salarioBase) { this.salarioBase = salarioBase; }
        public double GetBono() { return bono; }
        public void SetBono(double bono) { this.bono = bono; }

        public double CalcularSalario()
        {
            return salarioBase + bono;
        }

        // no usar override
        public string GetInfo()
        {
            return $"{ObtenerDatos()} | Tipo: Base | Salario Total: ${CalcularSalario():F2}";
        }
    }
}
