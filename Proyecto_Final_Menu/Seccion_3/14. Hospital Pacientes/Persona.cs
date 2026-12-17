namespace Proyecto_Final_Menu.Seccion_3._14._Hospital_Pacientes
{
    public class Persona
    {
        private string nombre;
        private int edad;

        public Persona(string nombre, int edad)
        {
            this.nombre = nombre;
            this.edad = edad;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public int GetEdad() { return edad; }
        public void SetEdad(int edad) { this.edad = edad; }

        public string ObtenerDatos()
        {
            return $"Nombre: {nombre} | Edad: {edad}";
        }
    }
}
