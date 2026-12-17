namespace Proyecto_Final_Menu.Seccion_4._18._Paqueteria
{
    public class Paquete
    {

        private string codigo;
        private double peso;
        private string destino;

        public Paquete(string codigo, double peso, string destino)
        {
            this.codigo = codigo;
            this.peso = peso;
            this.destino = destino;
        }

        public string GetCodigo() { return codigo; }
        public void SetCodigo(string codigo) { this.codigo = codigo; }

        public double GetPeso() { return peso; }
        public void SetPeso(double peso) { this.peso = peso; }

        public string GetDestino() { return destino; }
        public void SetDestino(string destino) { this.destino = destino; }

        public virtual double CalcularCostoEnvio()
        {
            return peso * 15.0;
        }

        public virtual string GetInfo()
        {
            return $"Código: {codigo} | Peso: {peso} kg | Destino: {destino} | " +
                   $"Costo envío: ${CalcularCostoEnvio():F2}";
        }
    }
}
