namespace Proyecto_Final_Menu.Seccion_4._20._Veterinaria
{

    public class Perro : Animal
    {
        private string raza;

        public Perro(string nombre, int edad, string raza)
            : base(nombre, edad)
        {
            this.raza = raza;
        }

        public string GetRaza() { return raza; }
        public void SetRaza(string raza) { this.raza = raza; }

        public double CalcularCostoConsulta()
        {
            return 300.0;
        }

        public string GetInfo()
        {
            return $"[PERRO] {ObtenerDatos()} | Raza: {raza} | " +
                   $"Costo consulta: ${CalcularCostoConsulta():F2}";
        }
    }
}
