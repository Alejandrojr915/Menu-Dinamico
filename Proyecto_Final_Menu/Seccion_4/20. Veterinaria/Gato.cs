namespace Proyecto_Final_Menu.Seccion_4._20._Veterinaria
{

    public class Gato : Animal
    {
        private string color;

        public Gato(string nombre, int edad, string color)
            : base(nombre, edad)
        {
            this.color = color;
        }

        public string GetColor() { return color; }
        public void SetColor(string color) { this.color = color; }

        public double CalcularCostoConsulta()
        {
            return 250.0;
        }

        public string GetInfo()
        {
            return $"[GATO]  {ObtenerDatos()} | Color: {color} | " +
                   $"Costo consulta: ${CalcularCostoConsulta():F2}";
        }
    }
}
