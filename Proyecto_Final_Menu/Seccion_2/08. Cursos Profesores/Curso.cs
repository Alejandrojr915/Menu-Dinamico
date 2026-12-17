namespace Proyecto_Final_Menu.Seccion_2._8._Cursos_Profesores
{
    public class Curso
    {
        private string nombreCurso;
        private Profesor profesor;
        private string[] estudiantes;
        private int cantidadEstudiantes;

        public Curso(string nombreCurso, Profesor profesor, int maxEstudiantes)
        {
            this.nombreCurso = nombreCurso;
            this.profesor = profesor;
            this.estudiantes = new string[maxEstudiantes];
            this.cantidadEstudiantes = 0;
        }

        public string GetNombreCurso() { return nombreCurso; }
        public void SetNombreCurso(string nombre) { this.nombreCurso = nombre; }

        public Profesor GetProfesor() { return profesor; }
        public void SetProfesor(Profesor p) { this.profesor = p; }

        public int GetCantidadEstudiantes() { return cantidadEstudiantes; }

        public string AgregarEstudiante(string nombre)
        {
            if (cantidadEstudiantes < estudiantes.Length)
            {
                estudiantes[cantidadEstudiantes] = nombre;
                cantidadEstudiantes++;
                return $"Estudiante '{nombre}' agregado al curso '{nombreCurso}'.";
            }
            else
            {
                return $"No se pueden agregar más estudiantes. El cupo del curso '{nombreCurso}' está lleno.";
            }
        }

        public string MostrarEstudiantes()
        {
            if (cantidadEstudiantes == 0)
                return "  No hay estudiantes registrados.";

            string lista = "";
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                lista += $"    {i + 1}. {estudiantes[i]}\n";
            }
            return lista.TrimEnd('\n');
        }

        public string GetInfo()
        {
            return $"Curso: {nombreCurso} | {profesor.GetInfo()} | Estudiantes inscritos: {cantidadEstudiantes}";
        }
    }
}
