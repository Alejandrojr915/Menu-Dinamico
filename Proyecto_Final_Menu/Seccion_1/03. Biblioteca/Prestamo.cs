using System;
using System.Collections.Generic;


namespace Proyecto_Final_Menu.Biblioteca
{
    internal class Prestamo
    {
        private Libro libro;
        private Usuario usuario;

        public Prestamo(Libro libro, Usuario usuario)
        {
            this.libro = libro;
            this.usuario = usuario;
        }

        public bool RealizarPrestamo()
        {
            // Valida disponibilidad con un if
            if (libro.IsDisponible())
            {
                libro.SetDisponible(false); // Cambia disponibilidad
                return true;
            }
            return false;
        }

        public string GetInfo()
        {
            return $"Préstamo -> {libro.GetTitulo()} asignado a: {usuario.GetNombre()} (Matrícula: {usuario.GetMatricula()})";
        }
    }
}
