namespace Proyecto_Final_Menu.Seccion_4._20._Veterinaria
{

    public class Cita
    {

        private Animal animal;
        private string fecha;
        private int tipoAnimal;

        public Cita(Animal animal, string fecha, int tipoAnimal)
        {
            this.animal = animal;
            this.fecha = fecha;
            this.tipoAnimal = tipoAnimal;
        }

        public Animal GetAnimal() { return animal; }
        public void SetAnimal(Animal a) { this.animal = a; }

        public string GetFecha() { return fecha; }
        public void SetFecha(string fecha) { this.fecha = fecha; }

        public int GetTipoAnimal() { return tipoAnimal; }

        public double GetCostoConsulta()
        {
            if (tipoAnimal == 1)
            {
                return ((Perro)animal).CalcularCostoConsulta();
            }
            else
            {
                return ((Gato)animal).CalcularCostoConsulta();
            }
        }

        public string GetInfo()
        {
            string infoAnimal = tipoAnimal == 1
                ? ((Perro)animal).GetInfo()
                : ((Gato)animal).GetInfo();

            return $"Fecha: {fecha} | {infoAnimal}";
        }
    }
}
