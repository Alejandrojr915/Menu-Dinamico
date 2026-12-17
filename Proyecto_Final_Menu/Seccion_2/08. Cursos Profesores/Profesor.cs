namespace Proyecto_Final_Menu.Seccion_2._8._Cursos_Profesores
{
    public class Profesor
    {
        private string nombre;
        private string especialidad;

        public Profesor(string nombre, string especialidad)
        {
            this.nombre = nombre;
            this.especialidad = especialidad;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public string GetEspecialidad() { return especialidad; }
        public void SetEspecialidad(string especialidad) { this.especialidad = especialidad; }

        public string GetInfo()
        {
            return $"Profesor: {nombre} | Especialidad: {especialidad}";
        }
    }
}
