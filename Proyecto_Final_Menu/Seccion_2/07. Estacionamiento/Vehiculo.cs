namespace Proyecto_Final_Menu.Seccion_2._7._Estacionamiento
{
    public class Vehiculo
    {

        private string placa;
        private string marca;
        private string horaEntrada;

        public Vehiculo(string placa, string marca, string horaEntrada)
        {
            this.placa = placa;
            this.marca = marca;
            this.horaEntrada = horaEntrada;
        }

        public string GetPlaca() { return placa; }
        public void SetPlaca(string placa) { this.placa = placa; }

        public string GetMarca() { return marca; }
        public void SetMarca(string marca) { this.marca = marca; }

        public string GetHoraEntrada() { return horaEntrada; }
        public void SetHoraEntrada(string hora) { this.horaEntrada = hora; }

        public string GetInfo()
        {
            return $"Placa: {placa} | Marca: {marca} | Hora de Entrada: {horaEntrada}";
        }
    }
}
