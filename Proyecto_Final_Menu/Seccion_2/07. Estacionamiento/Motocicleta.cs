namespace Proyecto_Final_Menu.Seccion_2._7._Estacionamiento
{
    public class Motocicleta : Vehiculo
    {
        private int cilindrada;

        public Motocicleta(string placa, string marca, string horaEntrada, int cilindrada)
            : base(placa, marca, horaEntrada)
        {
            this.cilindrada = cilindrada;
        }

        public int GetCilindrada() { return cilindrada; }
        public void SetCilindrada(int cilindrada) { this.cilindrada = cilindrada; }

        public double CalcularCobro(int horas)
        {
            return horas * 15.0;
        }

        public string GetInfoMoto()
        {
            return $"{GetInfo()} | Cilindrada: {cilindrada}cc | Tipo: Motocicleta";
        }
    }
}
