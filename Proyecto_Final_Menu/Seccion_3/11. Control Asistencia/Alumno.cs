namespace Proyecto_Final_Menu.Seccion_3._11._Control_Asistencia
{
    public class Alumno
    {
        private string nombre;
        private string matricula;
        private bool[] asistencias;

        public Alumno(string nombre, string matricula, int totalDias)
        {
            this.nombre = nombre;
            this.matricula = matricula;
            this.asistencias = new bool[totalDias];
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public string GetMatricula() { return matricula; }
        public void SetMatricula(string matricula) { this.matricula = matricula; }

        public bool[] GetAsistencias() { return asistencias; }

        public void RegistrarAsistencia(int dia, bool asistio)
        {
            if (dia >= 0 && dia < asistencias.Length)
            {
                asistencias[dia] = asistio;
            }
        }

        public double CalcularPorcentaje()
        {
            int presentes = 0;
            for (int i = 0; i < asistencias.Length; i++)
            {
                if (asistencias[i])
                    presentes++;
            }
            return asistencias.Length > 0 ? (presentes * 100.0) / asistencias.Length : 0;
        }

        public string GetInfo()
        {
            double porcentaje = CalcularPorcentaje();
            string derecho = porcentaje >= 80 ? "SÍ tiene derecho a examen" : "NO tiene derecho a examen";
            return $"Alumno: {nombre} | Matrícula: {matricula} | " +
                   $"Asistencia: {porcentaje:F1}% | {derecho}";
        }
    }
}
