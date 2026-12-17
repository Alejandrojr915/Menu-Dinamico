namespace Proyecto_Final_Menu.Nomina_Empleados
{
    internal class Empleado
    {

        private string nombre;
        private int edad;

        
        public Empleado(string nombre, int edad)
        {
            this.nombre = nombre;
            this.edad = edad;
        }

        // Getters y Setters
        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }
        public int GetEdad() { return edad; }
        public void SetEdad(int edad) { this.edad = edad; }

        public string ObtenerDatos()
        {
            return $"Empleado: {nombre} | Edad: {edad}";
        }
    }
}
