namespace Proyecto_Final_Menu.Seccion_4._16._Evaluacion_Deportiva
{

    public class Futbolista : Deportista
    {
        private int goles;

        public Futbolista(string nombre, int edad, int goles)
            : base(nombre, edad)
        {
            this.goles = goles;
        }

        public int GetGoles() { return goles; }
        public void SetGoles(int goles) { this.goles = goles; }

        public double CalcularRendimiento()
        {
            return goles * 10.0;
        }

        public string GetInfo()
        {
            return $"{ObtenerDatos()} | Deporte: Fútbol | Goles: {goles} | " +
                   $"Rendimiento: {CalcularRendimiento()} pts";
        }
    }
}
