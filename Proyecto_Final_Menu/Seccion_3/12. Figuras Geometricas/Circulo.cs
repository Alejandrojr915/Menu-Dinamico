namespace Proyecto_Final_Menu.Seccion_3._12._Figuras_Geometricas
{

    public class Circulo : Figura
    {
        private double radio;

        public Circulo(double radio) : base("Círculo")
        {
            this.radio = radio;
        }

        public double GetRadio() { return radio; }
        public void SetRadio(double radio) { this.radio = radio; }

        public override double CalcularArea()
        {
            return Math.PI * radio * radio;
        }

        public override string GetInfo()
        {
            return $"Figura: {GetNombre()} | Radio: {radio} | Área: {CalcularArea():F4}";
        }
    }
}
