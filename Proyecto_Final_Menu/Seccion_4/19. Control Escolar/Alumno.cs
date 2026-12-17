namespace Proyecto_Final_Menu.Seccion_4._19._Control_Escolar
{
    public class Alumno
    {

        private string nombre;
        private Materia[] materias;
        private int cantidadMaterias;

        public Alumno(string nombre, int totalMaterias)
        {
            this.nombre = nombre;
            this.materias = new Materia[totalMaterias];
            this.cantidadMaterias = 0;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public int GetCantidadMaterias() { return cantidadMaterias; }

        public void AgregarMateria(Materia m)
        {
            if (cantidadMaterias < materias.Length)
            {
                materias[cantidadMaterias] = m;
                cantidadMaterias++;
            }
        }

        public double CalcularPromedio()
        {
            if (cantidadMaterias == 0) return 0;
            double suma = 0;
            for (int i = 0; i < cantidadMaterias; i++)
            {
                suma += materias[i].GetCalificacion();
            }
            return suma / cantidadMaterias;
        }

        public string ObtenerEstado()
        {
            return CalcularPromedio() >= 70 ? "Aprobado" : "Reprobado";
        }

        public string GetInfo()
        {
            string info = $"Alumno: {nombre} | Promedio: {CalcularPromedio():F2} | Estado: {ObtenerEstado()}\n";
            info += "  Materias:\n";
            for (int i = 0; i < cantidadMaterias; i++)
            {
                info += $"    - {materias[i].GetInfo()}\n";
            }
            return info.TrimEnd('\n');
        }
    }
}
