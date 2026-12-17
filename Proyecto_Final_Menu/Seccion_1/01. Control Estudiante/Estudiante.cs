namespace Proyecto_Final_Menu.Control_Estudiante
{
    public class Estudiante : Persona
    {
        private string matricula;
        private double[] calificaciones;

        public Estudiante(string nombre, int edad, string matricula, double[] calificaciones)
            : base(nombre, edad)
        {
            this.matricula = matricula;
            this.calificaciones = calificaciones;
        }

        public string GetMatricula() { return matricula; }
        public void SetMatricula(string matricula) { this.matricula = matricula; }

        public double[] GetCalificaciones() { return calificaciones; }
        public void SetCalificaciones(double[] calificaciones) { this.calificaciones = calificaciones; }
     
        public double CalcularPromedio()
        {
            double suma = 0;
            for (int i = 0; i < calificaciones.Length; i++)
            {
                suma += calificaciones[i];
            }
            return calificaciones.Length > 0 ? suma / calificaciones.Length : 0;
        }
        
        public string ObtenerEstado()
        {
            double promedio = CalcularPromedio();
            return promedio >= 70 ? "Aprobado" : "Reprobado";
        }
       
        public string GetInfo()
        {           
            return $"{ObtenerDatos()} | Matrícula: {matricula} | Promedio: {CalcularPromedio():F1} | Estado: {ObtenerEstado()}";
        }
    }
}

