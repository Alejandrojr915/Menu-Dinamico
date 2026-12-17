namespace Proyecto_Final_Menu.Seccion_3._13._Cine_Boletos
{
    public class Pelicula
    {

        private string titulo;
        private string clasificacion;
        private int asientosDisponibles;

        public Pelicula(string titulo, string clasificacion, int asientosDisponibles)
        {
            this.titulo = titulo;
            this.clasificacion = clasificacion;
            this.asientosDisponibles = asientosDisponibles;
        }

        public string GetTitulo() { return titulo; }
        public void SetTitulo(string titulo) { this.titulo = titulo; }

        public string GetClasificacion() { return clasificacion; }
        public void SetClasificacion(string clasificacion) { this.clasificacion = clasificacion; }

        public int GetAsientosDisponibles() { return asientosDisponibles; }
        public void SetAsientosDisponibles(int asientos) { this.asientosDisponibles = asientos; }

        public string GetInfo()
        {
            return $"Título: {titulo} | Clasificación: {clasificacion} | " +
                   $"Asientos disponibles: {asientosDisponibles}";
        }
    }
}
