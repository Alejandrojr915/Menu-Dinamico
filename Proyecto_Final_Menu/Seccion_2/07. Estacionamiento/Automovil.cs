namespace Proyecto_Final_Menu.Seccion_2._7._Estacionamiento
{
    public class Automovil : Vehiculo
    {
        private int puertas;

        public Automovil(string placa, string marca, string horaEntrada, int puertas)
            : base(placa, marca, horaEntrada)
        {
            this.puertas = puertas;
        }

        public int GetPuertas() { return puertas; }
        public void SetPuertas(int puertas) { this.puertas = puertas; }

        public double CalcularCobro(int horas)
        {
            return horas * 30.0;
        }

        public string GetInfoAuto()
        {
            return $"{GetInfo()} | Puertas: {puertas} | Tipo: Automóvil";
        }
    }
}
