namespace Proyecto_Final_Menu.Seccion_3._12._Figuras_Geometricas
{
    public class Triangulo : Figura
    {
        private double base_;
        private double altura;

        public Triangulo(double base_, double altura) : base("Triángulo")
        {
            this.base_ = base_;
            this.altura = altura;
        }

        public double GetBase() { return base_; }
        public void SetBase(double base_) { this.base_ = base_; }

        public double GetAltura() { return altura; }
        public void SetAltura(double altura) { this.altura = altura; }

        public override double CalcularArea()
        {
            return (base_ * altura) / 2.0;
        }

        public override string GetInfo()
        {
            return $"Figura: {GetNombre()} | Base: {base_} | Altura: {altura} | Área: {CalcularArea():F4}";
        }
    }
}
