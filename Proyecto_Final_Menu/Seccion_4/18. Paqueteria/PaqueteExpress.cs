namespace Proyecto_Final_Menu.Seccion_4._18._Paqueteria
{

    public class PaqueteExpress : Paquete
    {

        private double recargoExtra;

        public PaqueteExpress(string codigo, double peso, string destino, double recargoExtra)
            : base(codigo, peso, destino)
        {
            this.recargoExtra = recargoExtra;
        }

        public double GetRecargoExtra() { return recargoExtra; }
        public void SetRecargoExtra(double recargo) { this.recargoExtra = recargo; }

        public override double CalcularCostoEnvio()
        {
            return base.CalcularCostoEnvio() + recargoExtra;
        }

        public override string GetInfo()
        {
            return $"[EXPRESS] Código: {GetCodigo()} | Peso: {GetPeso()} kg | " +
                   $"Destino: {GetDestino()} | Recargo extra: ${recargoExtra:F2} | " +
                   $"Costo total: ${CalcularCostoEnvio():F2}";
        }
    }
}
