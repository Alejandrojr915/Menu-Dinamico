namespace Proyecto_Final_Menu.Seccion_4._16._Evaluacion_Deportiva
{

    public class Deportista
    {

        private string nombre;
        private int edad;

        public Deportista(string nombre, int edad)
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
