namespace Proyecto_Final_Menu.Seccion_4._16._Evaluacion_Deportiva
{

    public class Nadador : Deportista
    {
        private int medallas;

        public Nadador(string nombre, int edad, int medallas)
            : base(nombre, edad)
        {
            this.medallas = medallas;
        }

        public int GetMedallas() { return medallas; }
        public void SetMedallas(int medallas) { this.medallas = medallas; }

        public double CalcularRendimiento()
        {
            return medallas * 20.0;
        }

        public string GetInfo()
        {
            return $"{ObtenerDatos()} | Deporte: Natación | Medallas: {medallas} | " +
                   $"Rendimiento: {CalcularRendimiento()} pts";
        }
    }
}
