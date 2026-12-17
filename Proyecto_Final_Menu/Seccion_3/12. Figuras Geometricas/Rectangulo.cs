namespace Proyecto_Final_Menu.Seccion_3._12._Figuras_Geometricas
{
    public class Rectangulo : Figura
    {
        private double base_;
        private double altura;

        public Rectangulo(double base_, double altura) : base("Rectángulo")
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
            return base_ * altura;
        }

        public override string GetInfo()
        {
            return $"Figura: {GetNombre()} | Base: {base_} | Altura: {altura} | Área: {CalcularArea():F4}";
        }
    }
}
