namespace Proyecto_Final_Menu.Seccion_4._20._Veterinaria
{

    public class Animal
    {

        private string nombre;
        private int edad;

        public Animal(string nombre, int edad)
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
            return $"Nombre: {nombre} | Edad: {edad} año(s)";
        }
    }
}
