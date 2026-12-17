namespace Proyecto_Final_Menu.Control_Estudiante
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

        // Métodos Get y Set 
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
