namespace Proyecto_Final_Menu.Seccion_4._17._Control_Computadoras
{
    public class Computadora
    {

        private string marca;
        private string procesador;
        private int memoriaRAM;
        private bool disponible;

        public Computadora(string marca, string procesador, int memoriaRAM, bool disponible)
        {
            this.marca = marca;
            this.procesador = procesador;
            this.memoriaRAM = memoriaRAM;
            this.disponible = disponible;
        }

        public string GetMarca() { return marca; }
        public void SetMarca(string marca) { this.marca = marca; }

        public string GetProcesador() { return procesador; }
        public void SetProcesador(string procesador) { this.procesador = procesador; }

        public int GetMemoriaRAM() { return memoriaRAM; }
        public void SetMemoriaRAM(int ram) { this.memoriaRAM = ram; }

        public bool GetDisponible() { return disponible; }
        public void SetDisponible(bool disponible) { this.disponible = disponible; }

        public string Asignar(string usuario)
        {
            if (disponible)
            {
                disponible = false;
                return $"Computadora '{marca}' asignada a {usuario} correctamente.";
            }
            else
            {
                return $"Error: La computadora '{marca}' ya está en uso.";
            }
        }

        public string Liberar()
        {
            if (!disponible)
            {
                disponible = true;
                return $"Computadora '{marca}' liberada y disponible nuevamente.";
            }
            else
            {
                return $"La computadora '{marca}' ya está disponible.";
            }
        }

        public string GetInfo()
        {
            string estado = disponible ? "Disponible" : "En uso";
            return $"Marca: {marca} | CPU: {procesador} | RAM: {memoriaRAM} GB | Estado: {estado}";
        }
    }
}
