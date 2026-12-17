namespace Proyecto_Final_Menu.Seccion_4._19._Control_Escolar
{
    public class Materia
    {

        private string nombre;
        private double calificacion;

        public Materia(string nombre, double calificacion)
        {
            this.nombre = nombre;
            this.calificacion = calificacion;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public double GetCalificacion() { return calificacion; }
        public void SetCalificacion(double cal) { this.calificacion = cal; }

        public string GetInfo()
        {
            return $"{nombre}: {calificacion:F1}";
        }
    }
}
