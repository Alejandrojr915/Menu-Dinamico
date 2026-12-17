namespace Proyecto_Final_Menu.Seccion_3._12._Figuras_Geometricas
{

    public abstract class Figura
    {

        private string nombre;

        public Figura(string nombre)
        {
            this.nombre = nombre;
        }

        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }

        public abstract double CalcularArea();
        public abstract string GetInfo();
    }
}
