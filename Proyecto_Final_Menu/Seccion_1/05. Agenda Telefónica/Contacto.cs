using System;


namespace Proyecto_Final_Menu.Seccion_1._5._Agenda_Telefónica
{
    internal class Contacto
    {
        
        private string nombre;
        private string telefono;

        
        public Contacto(string nombre, string telefono)
        {
            this.nombre = nombre;
            this.telefono = telefono;
        }

        // Getters y Setters
        public string GetNombre() { return nombre; }
        public void SetNombre(string nombre) { this.nombre = nombre; }
        public string GetTelefono() { return telefono; }
        public void SetTelefono(string telefono) { this.telefono = telefono; }

        public string GetInfo()
        {
            return $"Contacto: {nombre} | Teléfono: {telefono}";
        }

        
        public bool CoincideNombre(string nombreBuscar)
        {
            if (string.IsNullOrEmpty(nombreBuscar)) return false;

         
            return this.nombre.Equals(nombreBuscar, StringComparison.OrdinalIgnoreCase);
        }
    }
}
